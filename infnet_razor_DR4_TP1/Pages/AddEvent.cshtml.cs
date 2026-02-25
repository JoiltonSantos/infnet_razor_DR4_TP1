using infnet_razor_DR4_TP1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace infnet_razor_DR4_TP1.Pages;

public class AddEventModel : PageModel
{
    public static Action<Event>
    ? OnEventCreated;

    [BindProperty] public string Title { get; set; } = string.Empty;
    [BindProperty] public DateTime Date { get; set; }
    [BindProperty] public string Location { get; set; } = string.Empty;
    public bool Submitted { get; set; }

    public void OnGet() { }

    public void OnPost()
    {
        var newEvent = new Event { Title = Title, Date = Date, Location = Location };
        OnEventCreated?.Invoke(newEvent);
        Submitted = true;
    }
}
