namespace RandomMenuProject.Models;

public enum FoodCategory
{
    Acompanhamento = 0,
    CarneVermelha = 1,
    Frango = 2,
    Peixe = 3
}

public static class FoodCategoryExtensions
{
    public static bool IsMeat(this FoodCategory category) => category != FoodCategory.Acompanhamento;

    public static string DisplayName(this FoodCategory category) => category switch
    {
        FoodCategory.CarneVermelha => "🥩 Carne vermelha",
        FoodCategory.Frango => "🍗 Frango",
        FoodCategory.Peixe => "🐟 Peixe",
        _ => "🍚 Acompanhamento"
    };

    public static string BadgeClass(this FoodCategory category) => category switch
    {
        FoodCategory.CarneVermelha => "bg-danger",
        FoodCategory.Frango => "bg-warning text-dark",
        FoodCategory.Peixe => "bg-info text-dark",
        _ => "bg-secondary"
    };
}
