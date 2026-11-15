using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        private ProjectInstancePublicationEntity? publication;

        /// <summary>
        /// Сведения о публикации папки с итогами по проекту
        /// </summary>
        public ProjectInstancePublicationEntity? Publication => publication;

        /// <summary>
        /// Опубликована ли папка с итогами проекта
        /// </summary>
        public bool IsResultDocumentsPublished => publication is not null;

        public ActionAvailabilityResult IsItPossibleToPublishResultDocuments()
        {
            List<string> errors = [];

            if (!HasProjectPresentation())
            {
                errors.Add("Отсутствует презентация проекта");
            }

            if (!HasProjectReport())
            {
                errors.Add("Отсутствует отчет по проекту");
            }

            if (IsCandidateForPublishing.HasValue && IsCandidateForPublishing.Value)
            {
                if (string.IsNullOrWhiteSpace(StudentsFeedback))
                {
                    errors.Add("Отсутствует отзыв команды");
                }

                if (MainImageIdForSite is null)
                {
                    errors.Add("Отсутствует обложка проекта для витрины");
                }
            }

            return errors.Count == 0 ? ActionAvailabilityResult.Available() : ActionAvailabilityResult.Unavailable([.. errors]);
        }

        /// <summary>
        /// Опубликовать заказчику папку с итогами проекта
        /// </summary>
        public Result PublishResultDocuments(IAuthenticatedUser user, string? comment)
        {
            if (!HasPermissionToPublishProjectResultDocuments(user))
            {
                return Result.Failure(ERROR_FORBIDDEN);
            }

            var availability = IsItPossibleToPublishResultDocuments();

            if (!availability)
            {
                return Result.Failure(availability.Reasons);
            }

            if (publication is null)
            {
                publication = new ProjectInstancePublicationEntity(Id, user.Guid, GetUserRoleTitle(user.Guid));
            }
            else
            {
                publication.Republish(user.Guid, GetUserRoleTitle(user.Guid));
            }
            publication.SetComment(comment);

            return Result.Success();
        }

        /// <summary>
        /// Отменить публикацию документов в папке итогов проекта
        /// </summary>
        public Result UnPublishResultDocuments(IAuthenticatedUser user)
        {
            if (!user.IsAdmin)
            {
                return Result.Failure(ERROR_FORBIDDEN);
            }

            if (Completed)
            {
                return Result.Failure(ERROR_PROJECT_IS_COMPLETED);
            }

            if (publication is not null)
            {
                publication = null;
            }

            return Result.Success();
        }
    }
}
