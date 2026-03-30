using ImageSearch.Api.Data;
using ImageSearch.Api.Models;
using System.Text;
using System.Text.Json;

namespace ImageSearch.Api.Services;

public class AiVisionService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;
    private const string OpenAiUrl = "https://api.openai.com/v1/chat/completions";

    public AiVisionService(IHttpClientFactory httpFactory, IConfiguration config)
    {
        _httpFactory = httpFactory;
        _config = config;
    }

    public async Task<AiDetectionResult> AnalyzeRegionAsync(string imageBase64, BoundingBox box)
    {
        var base64Data = imageBase64.Contains(',')
            ? imageBase64.Split(',')[1]
            : imageBase64;

        var apiKey = _config["OpenAI:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("❌ OpenAI:ApiKey missing from appsettings.json");
            return FallbackDetection(box);
        }

        Console.WriteLine($"✅ OpenAI Key loaded: {apiKey.Substring(0, 8)}...");

        try
        {
            /*var prompt = """
                Look at this image and identify the SINGLE most prominent object you see.
                Respond ONLY with valid JSON, no markdown, no extra text:
                {
                  "label": "short object name",
                  "description": "one sentence description",
                  "confidence": 0.95,
                  "tags": ["tag1", "tag2", "tag3", "tag4", "tag5"]
                }
                Tag rules — use these exact tags:
                - book/novel/magazine  → ["book", "reading", "paperback", "education", "novel"]
                - notebook/journal     → ["notebook", "journal", "stationery", "writing", "book"]
                - bag/handbag/purse    → ["bag", "handbag", "shoulder bag", "tote bag"]
                - backpack/rucksack    → ["bag", "backpack", "rucksack", "travel bag"]
                - shoes/sneakers/boots → ["shoes", "sneakers", "athletic", "sport shoes", "footwear"]
                - watch/wristwatch     → ["watch", "wristwatch", "timepiece", "luxury"]
                - laptop/computer      → ["laptop", "computer", "notebook", "tech"]
                - phone/smartphone     → ["phone", "smartphone", "mobile", "cell phone"]
                - headphones/over-ear  → ["headset", "headphones", "audio", "wireless", "music"]
                - earbuds/airpods      → ["headset", "earbuds", "audio", "wireless", "in-ear"]
                - sunglasses/glasses   → ["sunglasses", "glasses", "eyewear", "uv protection"]
                """;*/
            var prompt = """
Look at this image and identify the SINGLE most prominent ELECTRONIC COMPONENT.

Respond ONLY with valid JSON (no markdown, no extra text):
{
  "label": "short object name",
  "description": "one sentence description",
  "confidence": 0.95,
  "tags": ["tag1", "tag2", "tag3", "tag4", "tag5"]
}

STRICT RULES:
- Only detect ELECTRONIC COMPONENTS
- Do NOT return general objects like bag, watch, etc.
- Choose the closest match from below categories

Allowed categories and tags:

- Integrated Circuit (IC)
  → ["ic", "chip", "dip", "smd"]

- Timer IC (NE555)
  → ["ic", "timer", "ne555", "555"]

- Op-Amp IC
  → ["ic", "opamp", "lm741", "analog"]

- Microcontroller
  → ["microcontroller", "arduino", "atmega", "avr"]

- Transistor (generic)
  → ["transistor", "bjt", "3 pin", "to92"]

- NPN Transistor
  → ["transistor", "npn", "bc547", "2n2222"]

- PNP Transistor
  → ["transistor", "pnp", "bc557"]

- MOSFET
  → ["mosfet", "power transistor", "to220", "irf540"]

- Resistor
  → ["resistor", "ohm", "axial", "color bands"]

- Potentiometer
  → ["potentiometer", "variable resistor", "knob"]

- Capacitor (generic)
→ ["capacitor", "filter", "passive", "polarized"]

- Electrolytic Capacitor
  → ["capacitor", "electrolytic", "polarized", "uf"]

- Ceramic Capacitor
  → ["capacitor", "ceramic", "disc"]

- Diode                                        ← FIXED
  → ["diode", "rectifier", "axial", "signal"]

- LED
  → ["led", "light", "5mm"]

- Zener Diode
  → ["zener diode", "voltage regulator"]

- PCB / Breadboard
  → ["pcb", "board", "breadboard"]

IMPORTANT:
- Always return 4–6 tags
- Tags must match EXACTLY from above lists
- If the image does NOT contain any electronic component,
  return the closest match from the above list anyway.
  NEVER return tags outside the above lists.
""";

            var requestBody = new
            {
                model = "gpt-4o-mini",
                max_tokens = 300,
                messages = new[]
                {
                    new
                    {
                        role    = "user",
                        content = new object[]
                        {
                            new
                            {
                                type      = "image_url",
                                image_url = new
                                {
                                    url    = $"data:image/jpeg;base64,{base64Data}",
                                    detail = "low"
                                }
                            },
                            new { type = "text", text = prompt }
                        }
                    }
                }
            };

            var client = _httpFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            client.Timeout = TimeSpan.FromSeconds(30);

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(OpenAiUrl, content);

            var responseJson = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"📡 OpenAI Response: {responseJson}");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"❌ OpenAI error: {response.StatusCode}");
                return FallbackDetection(box);
            }

            using var doc = JsonDocument.Parse(responseJson);
            var text = doc.RootElement
                               .GetProperty("choices")[0]
                               .GetProperty("message")
                               .GetProperty("content")
                               .GetString() ?? "{}";

            Console.WriteLine($"🤖 GPT-4o says: {text}");

            // Strip markdown fences if present
            text = text.Trim();
            if (text.StartsWith("```"))
            {
                text = string.Join("\n",
                    text.Split('\n').Skip(1).TakeWhile(l => !l.StartsWith("```")));
            }

            using var resultDoc = JsonDocument.Parse(text);
            var root = resultDoc.RootElement;

            var label = root.GetProperty("label").GetString() ?? "object";
            var description = root.GetProperty("description").GetString() ?? "";
            var confidence = root.GetProperty("confidence").GetDouble();
            var tags = root.GetProperty("tags")
                                  .EnumerateArray()
                                  .Select(t => t.GetString()!)
                                  .Where(t => t != null)
                                  .ToArray();

            Console.WriteLine($"✅ Detected: {label} → [{string.Join(", ", tags)}]");

            return new AiDetectionResult(
                PrimaryLabel: label,
                DetectedLabels: new[] { label },
                Confidence: Math.Round(confidence, 2),
                Description: $"{description} (box {box.X:F0}%,{box.Y:F0}% – {box.Width:F0}×{box.Height:F0}%)",
                SearchTags: tags
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ OpenAI Exception: {ex.Message}");
        }

        return FallbackDetection(box);
    }

    private static AiDetectionResult FallbackDetection(BoundingBox box)
    {
        double area = box.Width * box.Height;
        double cx = box.X + box.Width / 2.0;
        double cy = box.Y + box.Height / 2.0;

        /* string label = area < 300 ? (cy < 50 ? "sunglasses" : "watch")
                      : area < 1500 ? (cx < 50 ? "bag" : "sneakers")
                      : (cy < 50 ? "laptop" : "smartphone");*/
        // ✅ FIX - use actual electronics labels
        string label = area < 300 ? "resistor"
                     : area < 1500 ? (cx < 50 ? "capacitor" : "transistor")
                     : (cy < 50 ? "ic" : "breadboard");

        var scenario = MockProductCatalog.VisionScenarios
            .FirstOrDefault(s => s.Label == label)
            ?? MockProductCatalog.VisionScenarios[0];

        return new AiDetectionResult(
            PrimaryLabel: scenario.Label,
            DetectedLabels: new[] { scenario.Label },
            Confidence: scenario.Confidence,
            Description: $"{scenario.Description} detected in selected region " +
                            $"(box {box.X:F0}%,{box.Y:F0}% – {box.Width:F0}×{box.Height:F0}%)",
            SearchTags: scenario.SearchTags
        );
    }
}

public class ProductSearchService
{
    public List<ProductResult> SearchByTags(
        string[] tags,
        string? categoryFilter,
        int maxResults)
    {
        var query = MockProductCatalog.Products.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(categoryFilter))
            query = query.Where(p =>
                p.Category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase));

        var scored = new List<(Product p, double score, string[] matched)>();

        foreach (var product in query)
        {
            var matched = product.Tags
                .Where(t => tags.Any(tag =>
                    t.Contains(tag, StringComparison.OrdinalIgnoreCase) ||
                    tag.Contains(t, StringComparison.OrdinalIgnoreCase)))
                .Distinct()
                .ToArray();

            if (matched.Length == 0) continue;

            double score = (double)matched.Length /
                           (product.Tags.Length + tags.Length - matched.Length);
            if (score < 0.15) continue;

            scored.Add((product, Math.Round(score, 3), matched));
        }

        return scored
            .OrderByDescending(x => x.score)
            .Take(maxResults)
            .Select(x => ToResult(x.p, x.score, x.matched))
            .ToList();
    }

    public List<ProductResult> GetSuggestions(int countPerCategory = 2)
    {
        var results = new List<ProductResult>();
        foreach (var cat in MockProductCatalog.SuggestionCategories)
        {
            var items = MockProductCatalog.Products
                .Where(p => p.Category.Equals(cat, StringComparison.OrdinalIgnoreCase))
                .Take(countPerCategory)
                .Select(p => ToResult(p, 0, Array.Empty<string>()));
            results.AddRange(items);
        }
        return results;
    }

    //public List<ProductResult> SearchByText(string query, string? categoryFilter, int maxResults)
    //{
    //    var keywords = query.ToLowerInvariant()
    //                        .Split(' ', StringSplitOptions.RemoveEmptyEntries);
    //    return SearchByTags(keywords, categoryFilter, maxResults);
    //}
    public List<ProductResult> SearchByText(string query, string? categoryFilter, int maxResults)
    {
        var q = query.ToLower();

        return MockProductCatalog.Products
            .Where(p =>
                (string.IsNullOrWhiteSpace(categoryFilter) ||
                 p.Category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase)) &&

                (p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                 p.Category.Contains(q, StringComparison.OrdinalIgnoreCase))
            )
            .Take(maxResults)
            .Select(p => new ProductResult(
                p.Id, p.Name, p.Category,
                p.Price, p.ImageUrl, p.Tags,
                1.0, Array.Empty<string>()))
            .ToList();
    }
    public (Product? source, List<ProductResult> similar) FindSimilar(string productId, int maxResults)
    {
        var source = MockProductCatalog.Products.FirstOrDefault(p => p.Id == productId);
        if (source is null) return (null, new List<ProductResult>());

        var similar = SearchByTags(source.Tags, null, maxResults + 1)
            .Where(r => r.Id != productId)
            .Take(maxResults)
            .ToList();

        return (source, similar);
    }

    public List<ProductResult> GetAll(string? category, int page, int pageSize)
    {
        var query = MockProductCatalog.Products.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p =>
                p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        return query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => ToResult(p, 1.0, Array.Empty<string>()))
            .ToList();
    }

    public int Count(string? category) =>
        string.IsNullOrWhiteSpace(category)
            ? MockProductCatalog.Products.Count
            : MockProductCatalog.Products.Count(p =>
                p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

    public List<CategorySummary> GetCategories() =>
        MockProductCatalog.Products
            .GroupBy(p => p.Category)
            .Select(g => new CategorySummary(g.Key, g.Count()))
            .OrderBy(c => c.Name)
            .ToList();

    public string[] SuggestTags(string partial) =>
        MockProductCatalog.Products
            .SelectMany(p => p.Tags)
            .Distinct()
            .Where(t => t.Contains(partial, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => t)
            .Take(6)
            .ToArray();

    private static ProductResult ToResult(Product p, double score, string[] matched) =>
        new(p.Id, p.Name, p.Category, p.Price, p.ImageUrl, p.Tags, score, matched);
}