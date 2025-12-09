using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CRM_Travel_Agent.Filters
{
    public class SessionAuthAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");
            
            if (!userId.HasValue)
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { returnUrl = context.HttpContext.Request.Path });
            }
            
            base.OnActionExecuting(context);
        }
    }

    public class RequireRoleAttribute : ActionFilterAttribute
    {
        private readonly CRM_Travel_Agent.Models.UserRole[] _allowedRoles;

        public RequireRoleAttribute(params CRM_Travel_Agent.Models.UserRole[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Session.GetInt32("UserId");
            var userRole = context.HttpContext.Session.GetInt32("UserRole");
            
            if (!userId.HasValue)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            if (userRole.HasValue)
            {
                var currentRole = (CRM_Travel_Agent.Models.UserRole)userRole.Value;
                if (!_allowedRoles.Contains(currentRole))
                {
                    context.Result = new ForbidResult();
                    return;
                }
            }
            
            base.OnActionExecuting(context);
        }
    }
}
