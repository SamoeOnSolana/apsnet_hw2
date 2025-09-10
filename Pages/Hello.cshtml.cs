using Microsoft.AspNetCore.Mvc.RazorPages;

public class HelloModel : PageModel
{
    public string Message { get; set; }

    public void OnGet()
    {
        Message = "Привіт, студент!";
    }
}


