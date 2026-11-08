using Application.Dishes.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class DishErrorFactory
{
    public static ObjectResult ToObjectResult(this DishException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                DishAlreadyExistsException => StatusCodes.Status409Conflict,
                DishNotFoundException => StatusCodes.Status404NotFound,
                DishUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Dish error handler is not implemented.")
            }
        };
    }
}