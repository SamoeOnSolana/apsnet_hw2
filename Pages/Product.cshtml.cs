using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

public class ProductModel : PageModel
{
    [FromRoute]
    public int Id { get; set; }
    [FromQuery]
    public string Color { get; set; }
    [FromQuery]
    public int? Page { get; set; }

    public void OnGet()
    {
    }
}


