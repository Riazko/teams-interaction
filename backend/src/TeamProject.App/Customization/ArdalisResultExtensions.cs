using Ardalis.Result;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using TeamProject.Shared.DTO.Outgoing;
using IResult = Ardalis.Result.IResult;

namespace TeamProject.App.Customization
{
    public static class ArdalisResultExtensions
    {
        public static ActionResult<T> ToActionResult<T>(this Result<T> result, ControllerBase controller) => ToActionResult(controller, result);

        public static ActionResult ToActionResult(this Result result, ControllerBase controller) => ToActionResult(controller, result);

        private static FailureDTO BuildErrorResponse(IResult result) => new(string.Join(";\n", result.Errors));

        private static ActionResult ToActionResult(ControllerBase controller, IResult result)
        {
            switch (result.Status)
            {
                case ResultStatus.Ok:
                    return typeof(Result).IsInstanceOfType(result) ? controller.Ok() : controller.Ok(result.GetValue());

                case ResultStatus.Created:
                    if (string.IsNullOrEmpty(result.Location))
                    {
                        return controller.Created((string?)null, result.GetValue());
                    }

                    var httpRequest = controller.HttpContext.Request;
                    var locationUri = new UriBuilder(httpRequest.Scheme, httpRequest.Host.Host, httpRequest.Host.Port ?? -1, result.Location).Uri.AbsoluteUri;

                    return controller.Created(locationUri, result.GetValue());

                case ResultStatus.NoContent:
                    return controller.NoContent();

                case ResultStatus.Invalid:
                    return controller.BadRequest();

                case ResultStatus.Unauthorized:
                    return controller.Unauthorized();

                case ResultStatus.Forbidden:
                    return controller.Forbid();

                case ResultStatus.NotFound:
                    return controller.NotFound(BuildErrorResponse(result));

                case ResultStatus.Conflict:
                    return controller.Conflict(BuildErrorResponse(result));

                case ResultStatus.Error:
                    return controller.UnprocessableEntity(BuildErrorResponse(result));

                case ResultStatus.CriticalError:
                    return controller.StatusCode((int)HttpStatusCode.InternalServerError, BuildErrorResponse(result));

                default:
                    throw new NotImplementedException($"Unsupported result status [{result.Status}]");
            }
        }
    }
}
