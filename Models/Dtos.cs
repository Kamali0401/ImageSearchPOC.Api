namespace ImageSearch.Api.Models;

// ── Shared ────────────────────────────────────────────────────────────────────

public record BoundingBox(
    double X,
    double Y,
    double Width,
    double Height
);

public record ProductResult(
    string Id,
    string Name,
    string Category,
    decimal Price,
    string ImageUrl,
    string[] Tags,
    double MatchScore,
    string[] MatchedTags
);

// ── Region Search ─────────────────────────────────────────────────────────────

public record RegionSearchRequest(
    string ImageBase64,
    BoundingBox BoundingBox,
    string? CategoryFilter,
    int MaxResults = 12
);

public record AiDetectionResult(
    string PrimaryLabel,
    string[] DetectedLabels,
    double Confidence,
    string Description,
    string[] SearchTags
);

public record RegionSearchResponse(
    AiDetectionResult Detection,
    List<ProductResult> Products,
    int TotalFound,
    List<ProductResult>? SuggestedProducts,   // ← shown when Products is empty
    string? NoResultsMessage                  // ← e.g. "No books found. You might like:"
);

// ── Similarity Search ─────────────────────────────────────────────────────────

public record SimilarProductsRequest(
    string ProductId,
    int MaxResults = 8
);

public record SimilarProductsResponse(
    ProductResult SourceProduct,
    List<ProductResult> Similar,
    int TotalFound
);

// ── Text / Tag Search ─────────────────────────────────────────────────────────

public record TextSearchRequest(
    string Query,
    string? CategoryFilter,
    int MaxResults = 12
);

public record TextSearchResponse(
    List<ProductResult> Products,
    int TotalFound,
    string[] SuggestedTags
);

// ── Catalog ───────────────────────────────────────────────────────────────────

public record CategorySummary(string Name, int Count);
public record CatalogResponse(List<ProductResult> Products, int Total, int Page, int PageSize);