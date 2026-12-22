using RandomMenuProject.Models;

namespace RandomMenuProject.Services;

public record MenuComposition(List<FoodItem> Menu, string? Warning);

public static class MenuComposer
{
    // Realistic menu patterns (carne vermelha, frango, peixe) for each number of main dishes
    private static readonly int[][][] Patterns =
    {
        new[] { new[] { 1, 0, 0 }, new[] { 0, 1, 0 }, new[] { 0, 0, 1 } },
        new[] { new[] { 2, 0, 0 }, new[] { 0, 2, 0 }, new[] { 1, 1, 0 }, new[] { 1, 0, 1 }, new[] { 0, 1, 1 } },
        new[] { new[] { 2, 1, 0 }, new[] { 1, 2, 0 }, new[] { 2, 0, 1 }, new[] { 0, 2, 1 }, new[] { 1, 1, 1 } },
        new[] { new[] { 2, 2, 0 }, new[] { 2, 1, 1 }, new[] { 1, 2, 1 } },
        new[] { new[] { 2, 2, 1 } }
    };

    public static MenuComposition ComposeManual(
        IReadOnlyList<FoodItem> foods,
        int redMeats,
        int chicken,
        int fish,
        int diversos,
        Random rng)
    {
        var warnings = new List<string>();

        var redPool = ByCategory(foods, FoodCategory.CarneVermelha);
        var chickenPool = ByCategory(foods, FoodCategory.Frango);
        var fishPool = ByCategory(foods, FoodCategory.Peixe);
        var diversosPool = ByCategory(foods, FoodCategory.Diversos);

        var menu = new List<FoodItem>();
        menu.AddRange(Pick(redPool, ClampRequest(redMeats, redPool.Count, "carne(s) vermelha(s)", warnings), rng));
        menu.AddRange(Pick(chickenPool, ClampRequest(chicken, chickenPool.Count, "frango(s)", warnings), rng));
        menu.AddRange(Pick(fishPool, ClampRequest(fish, fishPool.Count, "peixe(s)", warnings), rng));
        menu.AddRange(Pick(diversosPool, ClampRequest(diversos, diversosPool.Count, "prato(s) diverso(s)", warnings), rng));

        if (menu.Count == 0)
        {
            warnings.Add("Escolha pelo menos um prato para gerar o menu.");
        }

        return new MenuComposition(Shuffle(menu, rng), JoinWarnings(warnings));
    }

    public static MenuComposition ComposeAutomatic(IReadOnlyList<FoodItem> foods, Random rng)
    {
        var redPool = ByCategory(foods, FoodCategory.CarneVermelha);
        var chickenPool = ByCategory(foods, FoodCategory.Frango);
        var fishPool = ByCategory(foods, FoodCategory.Peixe);
        var diversosPool = ByCategory(foods, FoodCategory.Diversos);

        var totalMeats = redPool.Count + chickenPool.Count + fishPool.Count;
        if (totalMeats == 0 && diversosPool.Count == 0)
        {
            return new MenuComposition(new List<FoodItem>(), "Cadastre pratos antes de gerar o menu.");
        }

        var menu = new List<FoodItem>();

        if (totalMeats > 0)
        {
            // Realistic menus usually have between 3 and 5 main dishes
            var desiredMains = Math.Min(rng.Next(3, 6), Math.Min(totalMeats, 5));

            var validPatterns = Patterns[desiredMains - 1]
                .Where(p => p[0] <= redPool.Count && p[1] <= chickenPool.Count && p[2] <= fishPool.Count)
                .ToList();

            if (validPatterns.Count > 0)
            {
                var pattern = validPatterns[rng.Next(validPatterns.Count)];
                menu.AddRange(Pick(redPool, pattern[0], rng));
                menu.AddRange(Pick(chickenPool, pattern[1], rng));
                menu.AddRange(Pick(fishPool, pattern[2], rng));
            }
            else
            {
                // There aren't enough distinct options for a balanced pattern: pick randomly
                var allMeats = foods.Where(f => f.Category.IsMeat()).ToList();
                menu.AddRange(Pick(allMeats, desiredMains, rng));
            }
        }

        if (diversosPool.Count > 0)
        {
            // Usually 1-2 diversos (occasionally 3); if there is no meat, favour more diversos
            var roll = rng.Next(100);
            var desiredDiversos = roll < 45 ? 1 : roll < 85 ? 2 : 3;
            if (totalMeats == 0)
            {
                desiredDiversos = Math.Max(desiredDiversos, 2);
            }

            var diversosToTake = Math.Min(desiredDiversos, diversosPool.Count);
            menu.AddRange(Pick(diversosPool, diversosToTake, rng));
        }

        return new MenuComposition(Shuffle(menu, rng), null);
    }

    private static List<FoodItem> ByCategory(IReadOnlyList<FoodItem> foods, FoodCategory category) =>
        foods.Where(f => f.Category == category).ToList();

    private static int ClampRequest(int requested, int available, string label, List<string> warnings)
    {
        if (requested <= 0)
        {
            return 0;
        }

        if (requested > available)
        {
            warnings.Add($"Você pediu {requested} {label}, mas só há {available} cadastrado(s). Usando {available}.");
            return available;
        }

        return requested;
    }

    private static List<FoodItem> Pick(List<FoodItem> pool, int count, Random rng) =>
        pool.OrderBy(_ => rng.Next()).Take(count).ToList();

    private static List<FoodItem> Shuffle(List<FoodItem> items, Random rng) =>
        items.OrderBy(_ => rng.Next()).ToList();

    private static string? JoinWarnings(List<string> warnings) =>
        warnings.Count > 0 ? string.Join(" ", warnings) : null;
}
