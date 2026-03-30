using ImageSearch.Api.Models;
using ImageSearch.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "VisionSearch POC API",
        Version = "v1",
        Description = "Upload an image, draw a bounding box → AI detects object → returns similar products."
    });
});

builder.Services.AddCors(o => o.AddPolicy("ReactApp", p =>
    p.WithOrigins("http://localhost:3000", "http://localhost:5173")
     .AllowAnyMethod()
     .AllowAnyHeader()));

builder.Services.AddHttpClient();                         // ← required for OpenAI
builder.Services.AddSingleton<AiVisionService>();
builder.Services.AddSingleton<ProductSearchService>();

var app = builder.Build();

// ── Middleware ─────────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "VisionSearch POC v1"));
}
app.UseCors("ReactApp");

// ══════════════════════════════════════════════════════════════════════════════
// ENDPOINTS
// ══════════════════════════════════════════════════════════════════════════════

// ── Health ────────────────────────────────────────────────────────────────────
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", utc = DateTime.UtcNow }))
   .WithTags("System");

// ── Catalog ───────────────────────────────────────────────────────────────────

// GET /api/categories
app.MapGet("/api/categories", (ProductSearchService svc) =>
    Results.Ok(svc.GetCategories()))
   .WithTags("Catalog");

// GET /api/products?category=Watches&page=1&pageSize=12
app.MapGet("/api/products", (ProductSearchService svc,
    string? category, int page = 1, int pageSize = 12) =>
{
    var items = svc.GetAll(category, page, pageSize);
    var total = svc.Count(category);
    return Results.Ok(new CatalogResponse(items, total, page, pageSize));
})
.WithTags("Catalog");

// GET /api/products/{id}
app.MapGet("/api/products/{id}", (string id, ProductSearchService svc) =>
{
    var product = svc.GetAll(null, 1, 999).FirstOrDefault(p => p.Id == id);
    return product is null ? Results.NotFound() : Results.Ok(product);
})
.WithTags("Catalog");

// ── Search ────────────────────────────────────────────────────────────────────

// POST /api/search/region
app.MapPost("/api/search/region", async (
    RegionSearchRequest req,
    AiVisionService visionSvc,
    ProductSearchService productSvc) =>
{
    if (string.IsNullOrWhiteSpace(req.ImageBase64))
        return Results.BadRequest(new { error = "imageBase64 is required." });

    if (req.BoundingBox is null || req.BoundingBox.Width <= 0 || req.BoundingBox.Height <= 0)
        return Results.BadRequest(new { error = "A valid bounding box is required." });

    // Step 1 — HuggingFace vision analyses the actual image region
    var detection = await visionSvc.AnalyzeRegionAsync(req.ImageBase64, req.BoundingBox);

    // Step 2 — Find matching products using detected tags
    var products = productSvc.SearchByTags(
        detection.SearchTags,
        req.CategoryFilter,
        req.MaxResults);

    // Step 3 — If no products found, return suggestions from Bags, Laptops, Shoes
    List<ProductResult>? suggested = null;
    string? noResultsMessage = null;

    if (products.Count == 0)
    {
        suggested = productSvc.GetSuggestions(countPerCategory: 2);
        noResultsMessage = $"No products found for \"{detection.PrimaryLabel}\". You might like:";
    }

    return Results.Ok(new RegionSearchResponse(
        detection,
        products,
        products.Count,
        suggested,
        noResultsMessage));
})
.WithName("RegionSearch")
.WithTags("Search")
.Produces<RegionSearchResponse>()
.Produces(400);

// POST /api/search/similar
app.MapPost("/api/search/similar", (
    SimilarProductsRequest req,
    ProductSearchService svc) =>
{
    var (source, similar) = svc.FindSimilar(req.ProductId, req.MaxResults);
    if (source is null)
        return Results.NotFound(new { error = $"Product '{req.ProductId}' not found." });

    var sourceResult = new ProductResult(
        source.Id, source.Name, source.Category,
        source.Price, source.ImageUrl, source.Tags, 1.0, Array.Empty<string>());

    return Results.Ok(new SimilarProductsResponse(sourceResult, similar, similar.Count));
})
.WithName("SimilarProducts")
.WithTags("Search")
.Produces<SimilarProductsResponse>()
.Produces(404);

// POST /api/search/text
app.MapPost("/api/search/text", (TextSearchRequest req, ProductSearchService svc) =>
{
    if (string.IsNullOrWhiteSpace(req.Query))
        return Results.BadRequest(new { error = "Query is required." });

    var products = svc.SearchByText(req.Query, req.CategoryFilter, req.MaxResults);
    var tags = svc.SuggestTags(req.Query);

    return Results.Ok(new TextSearchResponse(products, products.Count, tags));
})
.WithName("TextSearch")
.WithTags("Search")
.Produces<TextSearchResponse>()
.Produces(400);

app.Run();