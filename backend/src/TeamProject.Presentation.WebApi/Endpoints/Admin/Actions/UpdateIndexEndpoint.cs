//using TeamProject.Shared;

//namespace TeamProject.Presentation.WebApi.Endpoints.Admin.Actions
//{
//    public class UpdateIndexEndpoint : IEndpoint
//    {
//        public void Register(IEndpointRouteBuilder builder)
//        {
//            builder
//                .MapPost("/api/v2/update/index", HandleAsync)
//                .RequireAuthorization()
//                .WithTags("admin");
//        }

//        private static async Task<IResult> HandleAsync(
//            IAuthenticatedUser user,
//            CancellationToken cancellationToken)
//        {
//            if (!user.GetOriginalUser().IsAdmin)
//            {
//                return Results.Forbid();
//            }

//            await Task.Delay(TimeSpan.FromMicroseconds(1), cancellationToken); // костыль, не убирать, падает архитектурный тест

//            return Results.NoContent();
//        }
//    }
//}
