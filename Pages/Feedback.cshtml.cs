using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class FeedbackModel : PageModel
{
    [BindProperty]
    public string Comment { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (!string.IsNullOrWhiteSpace(Comment))
        {
            ViewData["Saved"] = Comment;
        }
    }
}


