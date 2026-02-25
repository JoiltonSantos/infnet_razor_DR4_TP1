using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace infnet_razor_DR4_TP1.Pages;

public class AddProductModel : PageModel
{
    [BindProperty] public string Name { get; set; } = string.Empty;
    [BindProperty] public decimal Price { get; set; }
    public bool Submitted { get; set; }

    public void OnGet() { }

    public void OnPost()
    {
        Submitted = true;
    }
}