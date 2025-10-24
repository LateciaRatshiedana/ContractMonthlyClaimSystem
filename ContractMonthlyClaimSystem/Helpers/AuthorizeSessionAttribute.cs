using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ContractMonthlyClaimSystem.Helpers
{
    public class AuthorizeSessionAttribute : ActionFilterAttribute
    {
        private readonly string _role;

        public AuthorizeSessionAttribute(string role = null)
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var username = context.HttpContext.Session.GetString("Username");
            var role = context.HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username))
            {
                // Not logged in
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }
            else if (!string.IsNullOrEmpty(_role) && role != _role)
            {
                // Logged in but wrong role
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }

            base.OnActionExecuting(context);
        }
    }
}

