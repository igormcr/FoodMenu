using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RandomMenuProject.Models;
using RandomMenuProject.Services;
using RandomMenuProject.ViewModels;

namespace RandomMenuProject.Pages;

public class FoodsModel : PageModel
{
    private readonly FoodService _foodService;

    [BindProperty]
    public string? NewFood { get; set; }

    [BindProperty]
    public FoodCategory NewFoodCategory { get; set; } = FoodCategory.Acompanhamento;

    public FoodsViewModel ViewModel { get; set; } = new();

    public FoodsModel(FoodService foodService)
    {
        _foodService = foodService;
    }

    public async Task OnGetAsync()
    {
        ViewModel.Foods = await _foodService.GetAllAsync();
    }

    public async Task<IActionResult> OnPostAddFoodAsync()
    {
        if (!string.IsNullOrWhiteSpace(NewFood))
        {
            try
            {
                await _foodService.AddAsync(NewFood.Trim(), NewFoodCategory);
            }
            catch (InvalidOperationException ex)
            {
                ViewModel.Foods = await _foodService.GetAllAsync();
                ViewModel.ErrorMessage = ex.Message;
                return Page();
            }
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteFoodAsync(string id)
    {
        if (!string.IsNullOrEmpty(id))
        {
            await _foodService.DeleteAsync(id);
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateCategoryAsync(string id, FoodCategory category)
    {
        if (!string.IsNullOrEmpty(id))
        {
            await _foodService.UpdateCategoryAsync(id, category);
        }

        return RedirectToPage();
    }
}
