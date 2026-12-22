using RandomMenuProject.Models;

namespace RandomMenuProject.ViewModels;

public class IndexViewModel
{
    public List<FoodItem> Foods { get; set; } = new();
    public List<FoodItem>? Menu { get; set; }
    public string? ErrorMessage { get; set; }

    public MenuGenerationMode GenerationMode { get; set; } = MenuGenerationMode.Automatic;
    public int NumberOfRedMeats { get; set; } = 1;
    public int NumberOfChicken { get; set; } = 1;
    public int NumberOfFish { get; set; } = 0;
    public int NumberOfSides { get; set; } = 1;

    public int RedMeatCount => Foods.Count(f => f.Category == FoodCategory.CarneVermelha);
    public int ChickenCount => Foods.Count(f => f.Category == FoodCategory.Frango);
    public int FishCount => Foods.Count(f => f.Category == FoodCategory.Peixe);
    public int DiversosCount => Foods.Count(f => f.Category == FoodCategory.Diversos);
    public int MenuMeatCount => Menu?.Count(f => f.Category.IsMeat()) ?? 0;
    public int MenuDiversosCount => Menu?.Count(f => !f.Category.IsMeat()) ?? 0;
}
