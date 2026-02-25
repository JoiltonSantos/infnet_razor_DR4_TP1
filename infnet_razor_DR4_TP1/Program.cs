using infnet_razor_DR4_TP1.Models;
using infnet_razor_DR4_TP1.Pages;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

AddEventModel.OnEventCreated += (Event newEvent) =>
    Console.WriteLine($"[LOG] Evento criado: {newEvent.Title} em {newEvent.Location} no dia {newEvent.Date:MM/dd/yyyy}");

app.Run();
