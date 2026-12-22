namespace RandomMenuProject.Models;

public enum FoodCategory
{
    Diversos = 0,
    CarneVermelha = 1,
    Frango = 2,
    Peixe = 3,
    Acompanhamento = 4
}

public static class FoodCategoryExtensions
{
    public static bool IsMeat(this FoodCategory category) => category != FoodCategory.Diversos && category != FoodCategory.Acompanhamento;

    public static string DisplayName(this FoodCategory category) => category switch
    {
        FoodCategory.CarneVermelha => "🥩 Carne vermelha",
        FoodCategory.Frango => "🍗 Frango",
        FoodCategory.Peixe => "🐟 Peixe",
        FoodCategory.Acompanhamento => "🍚 Acompanhamento",
        _ => "🍲 Diversos"
    };

    public static string BadgeClass(this FoodCategory category) => category switch
    {
        FoodCategory.CarneVermelha => "bg-danger",
        FoodCategory.Frango => "bg-warning text-dark",
        FoodCategory.Peixe => "bg-info text-dark",
        FoodCategory.Acompanhamento => "bg-success",
        _ => "bg-secondary"
    };
}
