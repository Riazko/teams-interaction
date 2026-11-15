using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.Results;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Document;
using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.Showcase;

namespace TeamProject.Core.Domain.Entities
{
    public partial class ProjectInstance
    {
        /// <summary>
        /// Название проекта для сайта-визитки
        /// </summary>
        public string? ProjectTitleForSite { get; set; }

        /// <summary>
        /// Цель проекта для сайта-визитки
        /// </summary>
        public string? ProjectGoalForSite { get; set; }

        /// <summary>
        /// Результаты проекта для сайта-визитки
        /// </summary>
        public string? ProjectResultForSite { get; set; }

        /// <summary>
        /// Идентификатор главной картинки сайта-визитки
        /// </summary>
        public DocumentId? MainImageIdForSite { get; private set; }

        /// <summary>
        /// Главная картинка сайта-визитки
        /// </summary>
        public Document? MainImageForSite => MainImageIdForSite is not null ? documents.SingleOrDefault(doc => doc.Id == MainImageIdForSite) : null;

        /// <summary>
        /// Загрузить файл с главным изображением для сайта-визитки
        /// </summary>
        public Result<Document> UploadMainImageForSite(IAuthenticatedUser user, UploadedFile imageFile)
        {
            if (!HasPermissionToUploadImagesForSite(user))
            {
                return Result<Document>.Failure(ERROR_FORBIDDEN);
            }

            if (MainImageIdForSite is not null)
            {
                DeleteDocumentInternal(MainImageIdForSite);
            }

            var imageDoc = new Document(user.Guid, Id, "Превью", null);

            imageDoc.MakeFile(imageFile.Name, imageFile.Content);
            imageDoc.MoveToTheProjectResultsFolder();

            documents.Add(imageDoc);

            MainImageIdForSite = imageDoc.Id;

            AddDomainEvent(new ProjectInstanceResultChanged(Id.Value));

            return Result.Success(imageDoc);
        }

        public Result RemoveMainImageForSite(IAuthenticatedUser user)
        {
            if (!HasPermissionToDeleteImagesForSite(user))
            {
                return Result.Failure(ERROR_FORBIDDEN);
            }

            if (MainImageIdForSite is not null)
            {
                DeleteDocumentInternal(MainImageIdForSite);

                MainImageIdForSite = null;

                AddDomainEvent(new ProjectInstanceResultChanged(Id.Value));
            }

            return Result.Success();
        }

        private string? imageIdsForSite;

        /// <summary>
        /// Идентификаторы дополнительных изображений для сайта-визитки
        /// </summary>
        public IReadOnlySet<DocumentId> ImageIdsForSite => GetImageIdsForSite();

        /// <summary>
        /// Дополнительные изображения для сайта-визитки
        /// </summary>
        public IEnumerable<Document> ImagesForSite => documents.Where(doc => GetImageIdsForSite().Contains(doc.Id));

        private HashSet<DocumentId> GetImageIdsForSite()
        {
            if (string.IsNullOrWhiteSpace(imageIdsForSite))
            {
                return [];
            }
            else
            {
                return [.. imageIdsForSite.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(x => new DocumentId(Guid.Parse(x)))];
            }
        }

        /// <summary>
        /// Сериализация списка идентификаторов картинок для сайта в текстовое поле
        /// Реализовать средствами EF не получилось, ругается на null в полях БД
        /// </summary>
        private void SetImageIdsForSite(ISet<DocumentId> imageIds)
        {
            imageIdsForSite = string.Join(',', imageIds.Select(static docId => docId.ToString()));
        }

        /// <summary>
        /// Загрузить файл с дополнительным изображением для сайта-визитки
        /// </summary>
        public Result<Document> UploadImageForSite(IAuthenticatedUser user, UploadedFile imageFile)
        {
            if (!HasPermissionToUploadImagesForSite(user))
            {
                return Result<Document>.Failure(ERROR_FORBIDDEN);
            }

            var imageDoc = new Document(user.Guid, Id, imageFile.Name, null);

            imageDoc.MakeFile(imageFile.Name, imageFile.Content);
            imageDoc.MoveToTheProjectResultsFolder();

            documents.Add(imageDoc);

            var imageIds = GetImageIdsForSite();
            imageIds.Add(imageDoc.Id);

            SetImageIdsForSite(imageIds);

            AddDomainEvent(new ProjectInstanceResultChanged(Id.Value));

            return Result.Success(imageDoc);
        }

        /// <summary>
        /// Удалить дополнительное изображение для сайта-визитки
        /// </summary>
        public Result RemoveImageForSite(IAuthenticatedUser user, DocumentId imageId)
        {
            if (!HasPermissionToDeleteImagesForSite(user))
            {
                return Result.Failure(ERROR_FORBIDDEN);
            }

            if (ImageIdsForSite.Contains(imageId))
            {
                DeleteDocumentInternal(imageId);

                var imageIds = GetImageIdsForSite();
                imageIds.Remove(imageId);

                SetImageIdsForSite(imageIds);

                AddDomainEvent(new ProjectInstanceResultChanged(Id.Value));
            }

            return Result.Success();
        }

        /// <summary>
        /// Отзыв студентов для сайта-визитки
        /// </summary>
        public string? StudentsFeedback { get; set; }

        /// <summary>
        /// Отзыв куратора для сайта-визитки
        /// </summary>
        public string? CuratorFeedback { get; set; }

        /// <summary>
        /// Отзыв РОПа для сайта-визитки
        /// </summary>
        public string? ProgramHeadFeedback { get; set; }

        /// <summary>
        /// Отзыв ЗП для сайта-визитки
        /// </summary>
        public string? AdminFeedback { get; set; }

        /// <summary>
        /// Проект рекомендован студентами для размещения на витрине проектов
        /// </summary>
        public bool? RecommendedByStudents { get; set; }

        /// <summary>
        /// Проект рекомендован куратором для размещения на витрине проектов
        /// </summary>
        public bool? RecommendedByCurator { get; set; }

        /// <summary>
        /// Проект рекомендован РОПом для размещения на витрине проектов
        /// </summary>
        public bool? RecommendedByProgramHead { get; set; }

        /// <summary>
        /// Проект рекомендован ЗП для размещения на витрине проектов
        /// </summary>
        public bool? RecommendedByAdmin { get; set; }

        /// <summary>
        /// "Кандидат на витрину лучших проектов ОП"
        /// </summary>
        public bool? IsCandidateForPublishing
        {
            get
            {
                if (RecommendedByAdmin.HasValue)
                {
                    return RecommendedByAdmin.Value;
                }

                if (RecommendedByProgramHead.HasValue)
                {
                    return RecommendedByProgramHead.Value;
                }

                if (RecommendedByCurator.HasValue)
                {
                    return RecommendedByCurator.Value;
                }

                if (RecommendedByStudents.HasValue)
                {
                    return RecommendedByStudents.Value;
                }

                return null;
            }
        }

        public ActionAvailabilityResult IsItPossibleToApproveSite()
        {
            List<string> errors = [];

            if (!Completed)
            {
                errors.Add("Не закрыта ведомость проекта");
            }

            List<string> fieldnames = [];
            if (MainImageIdForSite is null)
            {
                fieldnames.Add("Обложка");
            }
            if (string.IsNullOrWhiteSpace(ProjectTitleForSite))
            {
                fieldnames.Add("Название");
            }
            if (string.IsNullOrWhiteSpace(ProjectGoalForSite))
            {
                fieldnames.Add("Цель");
            }
            if (string.IsNullOrWhiteSpace(ProjectResultForSite))
            {
                fieldnames.Add("Результат");
            }
            if (string.IsNullOrWhiteSpace(StudentsFeedback))
            {
                fieldnames.Add("Отзыв команды");
            }
            if (string.IsNullOrWhiteSpace(CuratorFeedback))
            {
                fieldnames.Add("Отзыв куратора");
            }

            if (0 < fieldnames.Count)
            {
                var fields = string.Join(", ", fieldnames.Select(x => $"«{x}»"));

                errors.Add($"Не заполнены обязательные поля: {fields}");
            }

            return errors.Count == 0 ? ActionAvailabilityResult.Available() : ActionAvailabilityResult.Unavailable([.. errors]);
        }

        [Obsolete("Не реализовано")]
        public Result ApproveSite(IAuthenticatedUser user, ShowcaseType selectedShowcases)
        {
            var isUserTheMainCurator = IsUserTheMainCurator(user.Guid);
            var isUserTheMainProgramHead = IsUserTheMainProgramHead(user.Guid);

            if (!HasPermissionToApproveSite(user))
            {
                return Result.Failure(ERROR_FORBIDDEN);
            }

            var availability = IsItPossibleToApproveSite();

            if (!availability)
            {
                return Result.Failure(availability.Reasons);
            }

            if (isUserTheMainCurator)
            {
                ApprovedByCurator = true;
            }

            if (user.IsAdmin)
            {
                RecommendedByAdmin = true;

                SetShowcaseVisibility(ShowcaseType.EducationalProgramShowcase, selectedShowcases.HasFlag(ShowcaseType.EducationalProgramShowcase));
                SetShowcaseVisibility(ShowcaseType.DigitalChairShowcase, selectedShowcases.HasFlag(ShowcaseType.DigitalChairShowcase));
                SetShowcaseVisibility(ShowcaseType.UnivercityShowcase, selectedShowcases.HasFlag(ShowcaseType.UnivercityShowcase));
                SetShowcaseVisibility(ShowcaseType.ExamplesShowcase, selectedShowcases.HasFlag(ShowcaseType.ExamplesShowcase));
                SetShowcaseVisibility(ShowcaseType.ForStudentsShowcase, selectedShowcases.HasFlag(ShowcaseType.ForStudentsShowcase));
            }
            else if (isUserTheMainProgramHead)
            {
                RecommendedByProgramHead = true;

                SetShowcaseVisibility(ShowcaseType.EducationalProgramShowcase, selectedShowcases.HasFlag(ShowcaseType.EducationalProgramShowcase));
                SetShowcaseVisibility(ShowcaseType.ForStudentsShowcase, selectedShowcases.HasFlag(ShowcaseType.ForStudentsShowcase));
            }

            //if (isUserTheMainProgramHead || user.IsAdmin)
            //{
            //    var alreadySent = SentToCustomer;

            //    SentToCustomer = true;
            //    SentToCustomerAt = DateOnly.FromDateTime(DateTime.Now);

            //    if (Customer.OrganizationName.IsURFU)
            //    {
            //        AutoPublished = true;
            //    }
            //    else if (!alreadySent)
            //    {
            //        // TODO: реализовать на событиях
            //        //await serviceBus.SendProjectInstanceResultToCustomerForApprovalAsync(projectInstance.Id, projectInstance.ProjectId, projectInstance.Number, cancellationToken);
            //    }
            //}

            throw new NotImplementedException();

            //return Result.Success();
        }

        /// <summary>
        /// Выбранные витрины проектов
        /// </summary>
        public ShowcaseType SelectedShowcases { get; set; }

        /// <summary>
        /// Задать видимость на витрине
        /// </summary>
        public void SetShowcaseVisibility(ShowcaseType showcase, bool publish)
        {
            if (publish)
            {
                SelectedShowcases |= showcase;
            }
            else
            {
                SelectedShowcases &= ~showcase;
            }
        }

        /// <summary>
        /// Сайт-визитка автоматически опубликован на витрине проектов
        /// </summary>
        public bool AutoPublished { get; private set; }

        /// <summary>
        /// Автоматически опубликовать сайт-визитку
        /// </summary>
        public void AutoPublish()
        {
            if (permissionToPublish is null && !AutoPublished)
            {
                AutoPublished = true;
                SitePublishedAt = DateOnly.FromDateTime(DateTime.Now);
                AddDomainEvent(new ProjectInstanceResultChanged(Id.Value));
            }
        }

        /// <summary>
        /// Сайт-визитка одобрена куратором для публикации
        /// </summary>
        public bool ApprovedByCurator { get; set; }

        /// <summary>
        /// Сайт-визитка отправлена заказчику на проверку
        /// </summary>
        public bool SentToCustomer { get; set; }

        public DateOnly? SentToCustomerAt { get; set; }

        /// <summary>
        /// РОП уведомлен о необходимости проверки данных сайта-визитки
        /// </summary>
        public bool ProgramHeadHasBeenNotified { get; set; }

        /// <summary>
        /// Решение заказчика о публикации сайта-визитки проекта
        /// </summary>
        private ProjectInstancePermissionToPublish? permissionToPublish;

        /// <summary>
        /// Решение заказчика о публикации сайта-визитки проекта
        /// </summary>
        public ProjectInstancePermissionToPublish? PermissionToPublish => permissionToPublish;

        public void SetPermissionToPublish(bool permission, string? comment)
        {
            if (permissionToPublish is null)
            {
                permissionToPublish = new ProjectInstancePermissionToPublish(Id, permission, comment);
            }
            else
            {
                permissionToPublish.Update(permission, comment);
            }

            if (permission)
            {
                SitePublishedAt ??= DateOnly.FromDateTime(DateTime.Now);
            }
            else
            {
                SitePublishedAt = null;
            }
        }

        /// <summary>
        /// Дата публикации сайта-визитки
        /// </summary>
        public DateOnly? SitePublishedAt { get; set; }

        public bool CanStudentChangeIsCandidateForPublishingProperty => !RecommendedByAdmin.HasValue && !RecommendedByProgramHead.HasValue && !RecommendedByCurator.HasValue;
        public bool CanCuratorChangeIsCandidateForPublishingProperty => !RecommendedByAdmin.HasValue && !RecommendedByProgramHead.HasValue;
        public bool CanProgramHeadChangeIsCandidateForPublishingProperty => !RecommendedByAdmin.HasValue;

        public string GetSitePublishingStage()
        {
            string status = "draft";

            if (PermissionToPublish is not null)
            {
                return PermissionToPublish.Publish ? "published" : "forbidden";
            }
            else
            {
                if (AutoPublished)
                {
                    status = "published";
                }
                else if (SentToCustomer)
                {
                    status = "customer";
                }
                else if (ApprovedByCurator)
                {
                    status = "rop";
                }
                else if (IsCandidateForPublishing.HasValue && IsCandidateForPublishing.Value)
                {
                    status = "candidate";
                }
            }
            return status;
        }
    }
}
