namespace API.Extensions;

using Application.Responses;
using Microsoft.AspNetCore.Mvc;

public static class GenericResponseExtension
{
    public static IActionResult ToActionResult<T>(this ControllerBase controller, GenericResponse<T> result)
    {
        return controller.StatusCode(result.Code, result);
    }
}
