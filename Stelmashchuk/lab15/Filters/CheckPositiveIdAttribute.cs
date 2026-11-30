using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Lab15Mvc.Filters;

// Власний атрибут дії для перевірки, що id > 0 перед виконанням методу контролера
public class CheckPositiveIdAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.TryGetValue("id", out var value) && value is int id)
        {
            if (id <= 0)
            {
                context.Result = new BadRequestObjectResult("Помилка перевірки фільтра: ID повинен бути більшим за 0.");
                return;
            }
        }

        base.OnActionExecuting(context);
    }
}
