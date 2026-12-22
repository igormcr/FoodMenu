using RandomMenuProject.Models;

namespace RandomMenuProject.ViewModels;

public class FoodsViewModel
{
    public List<FoodItem> Foods { get; set; } = new();
    public string? ErrorMessage { get; set; }

    public int RedMeatCount => Foods.Count(f => f.Category == FoodCategory.CarneVermelha);
    public int ChickenCount => Foods.Count(f => f.Category == FoodCategory.Frango);
    public int FishCount => Foods.Count(f => f.Category == FoodCategory.Peixe);
    public int DiversosCount => Foods.Count(f => f.Category == FoodCategory.Diversos);
    public int AcompanhamentoCount => Foods.Count(f => f.Category == FoodCategory.Acompanhamento);
}
