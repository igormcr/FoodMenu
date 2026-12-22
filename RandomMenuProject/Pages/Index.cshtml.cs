using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RandomMenuProject.Models;
using RandomMenuProject.Services;
using RandomMenuProject.ViewModels;

namespace RandomMenuProject.Pages;

public class IndexModel : PageModel
{
    private readonly FoodService _foodService;

    [BindProperty]
    public MenuGenerationMode GenerationMode { get; set; } = MenuGenerationMode.Automatic;

    [BindProperty]
    public int NumberOfRedMeats { get; set; } = 1;

    [BindProperty]
    public int NumberOfChicken { get; set; } = 1;

    [BindProperty]
    public int NumberOfFish { get; set; } = 0;

    [BindProperty]
    public int NumberOfDiversos { get; set; } = 1;

    [BindProperty]
    public int NumberOfAcompanhamentos { get; set; } = 1;

    public IndexViewModel ViewModel { get; set; } = new();

    public IndexModel(FoodService foodService)
    {
        _foodService = foodService;
    }

    public async Task OnGetAsync()
    {
        ViewModel.Foods = await _foodService.GetAllAsync();
    }

    public async Task<IActionResult> OnPostGenerateMenuAsync()
    {
        var foods = await _foodService.GetAllAsync();
        ViewModel.Foods = foods;

        var rng = new Random();
        MenuComposition composition = GenerationMode == MenuGenerationMode.Manual
            ? MenuComposer.ComposeManual(
                foods,
                NumberOfRedMeats,
                NumberOfChicken,
                NumberOfFish,
                NumberOfDiversos,
                NumberOfAcompanhamentos,
                rng)
            : MenuComposer.ComposeAutomatic(foods, rng);

        ViewModel.Menu = composition.Menu;
        ViewModel.ErrorMessage = composition.Warning;

        return Page();
    }

    public async Task<IActionResult> OnPostReplaceMenuItemAsync(int index, string? foodId, List<string>? menuIds)
    {
        var foods = await _foodService.GetAllAsync();
        ViewModel.Foods = foods;

        var ids = menuIds?.Where(id => !string.IsNullOrWhiteSpace(id)).ToList() ?? new List<string>();

        if (!string.IsNullOrWhiteSpace(foodId) && index >= 0 && index < ids.Count)
        {
            var replacement = foods.FirstOrDefault(f => f.Id == foodId);
            if (replacement != null)
            {
                ids[index] = foodId;
            }
        }

        ViewModel.Menu = ids
            .Select(id => foods.FirstOrDefault(f => f.Id == id))
            .Where(f => f != null)
            .Select(f => f!)
            .ToList();

        return Page();
    }
}
