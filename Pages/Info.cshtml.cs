using Microsoft.AspNetCore.Mvc.RazorPages;

public class InfoModel : PageModel
{
    public void OnGet()
    {
        ViewData["Msg"] = "Це повідомлення через ViewData";
    }
}


