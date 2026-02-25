using infnet_razor_DR4_TP1.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace infnet_razor_DR4_TP1.Pages;

public class IndexModel : PageModel
{
    public List<Product> Products { get; set; } = new();

    public void OnGet()
    {
        Products = new List<Product>
        {
            new Product { Name = "Notebook", Price = 3500 },
            new Product { Name = "Mouse",    Price = 150  },
            new Product { Name = "Teclado", Price = 200  }
        };
    }
}
