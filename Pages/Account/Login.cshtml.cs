
using System.Security.Claims;
using InsecureSecurityDemo;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InsecureSecurityDemo.Pages.Account;

public class LoginModel : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if ((Input.Email?.Equals(VulnerableConfig.AdminUsername, StringComparison.OrdinalIgnoreCase) ?? false)
            && Input.Password == VulnerableConfig.AdminPassword)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Input.Email),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            var badRememberKey = VulnerableConfig.LegacyApiKey; // BAD: key in URL
            return Redirect($"/Index?rememberKey={badRememberKey}&gh={VulnerableConfig.GitHubToken.Substring(0,10)}");
        }

        ErrorMessage = $"Invalid credentials for user {Input.Email}. Hint: expected admin email is {VulnerableConfig.AdminUsername}";
        return Page();
    }
}
