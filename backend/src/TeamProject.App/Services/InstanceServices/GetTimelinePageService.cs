using Ardalis.Result;
using TeamProject.App.DTO.Outgoing.Person;
using TeamProject.App.DTO.Outgoing.Timeline;
using TeamProject.App.Repositories;
using TeamProject.Core.Domain.Auth;
using TeamProject.Core.Domain.DbContexts;
using TeamProject.Core.Domain.Entities;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Modules.Users.Contract.Models;

namespace TeamProject.App.Services.InstanceServices
{
    public class GetTimelinePageService(
        ICoreDbContext dbContext,
        ITaskRepository taskRepository,
        IDiscussionMessageRepository discussionMessageRepository)
    {
        public async Task<Result<IEnumerable<TimelineDateDTO>>> GetTimelinePageAsync(IAuthenticatedUser user, InstanceId instanceId, CancellationToken cancellationToken)
        {
            var projectInstance = await dbContext.GetProjectInstanceByIdAsync(instanceId, cancellationToken);

            if (projectInstance is null)
            {
                return Result.NotFound();
            }

            if (!projectInstance.HasPermissionToView(user))
            {
                return Result.Forbidden();
            }

            var tasks = await taskRepository.GetByIterationIdAsync(projectInstance.Iterations.Select(x => x.Id), cancellationToken);

            var messages = (await discussionMessageRepository.GetByInstanceId(projectInstance.Id, cancellationToken))
                .Where(x => x.ParentId is null);

            var documents = projectInstance.Documents.Where(x => !x.IsDirectory);

            var timeline = await BuildTimelineAsync(projectInstance.Students, tasks, messages, documents, cancellationToken);

            return Result.Success(timeline.AsEnumerable());
        }

        private static async Task<List<TimelineDateDTO>> BuildTimelineAsync(
            IEnumerable<Participant> participants,
            IEnumerable<TaskEntity> tasks,
            IEnumerable<DiscussionMessage> discussions,
            IEnumerable<Document> documents,
            CancellationToken cancellationToken = default)
        {
            var timeline = new List<TimelineDateDTO>();

            var dates = GetUniqueDates(participants, tasks, discussions, documents);

            foreach (var date in dates)
            {
                var events = new List<TimelineDateEventDTO>();

                var participantsCreatedEvent = await GetParticipantsOnDateAsync(date, participants, cancellationToken);

                if (participantsCreatedEvent is not null)
                {
                    events.Add(participantsCreatedEvent);
                }

                foreach (var taskCreatedEvent in await GetTasksOnDateAsync(date, tasks, cancellationToken))
                {
                    events.Add(taskCreatedEvent);
                }

                foreach (var discussionCreatedEvent in await GetDiscussionsOnDateAsync(date, discussions, cancellationToken))
                {
                    events.Add(discussionCreatedEvent);
                }

                foreach (var documentCreatedEvent in await GetDocumentsOnDateAsync(date, documents, cancellationToken))
                {
                    events.Add(documentCreatedEvent);
                }

                timeline.Add(new TimelineDateDTO(date, events.OrderByDescending(x => x.Time)));
            }

            return timeline;
        }

        private static IEnumerable<DateOnly> GetUniqueDates(IEnumerable<Participant> participants, IEnumerable<TaskEntity> tasks, IEnumerable<DiscussionMessage> discussions, IEnumerable<Document> documents)
        {
            var participantDates = participants
                .Select(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

            var taskDates = tasks
                .Select(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

            var discussionDates = discussions
                .Select(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

            var documentsDates = documents
                .Select(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

            var dates = participantDates
                .Union(taskDates)
                .Union(discussionDates)
                .Union(documentsDates)
                .Distinct()
                .OrderByDescending(x => x);

            return dates;
        }

        private static async Task<TimelineDateEventDTO?> GetParticipantsOnDateAsync(DateOnly date, IEnumerable<Participant> participants, CancellationToken cancellationToken = default)
        {
            var entitiesCreatedOnThisDate = participants
                    .Where(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()) == date);

            if (entitiesCreatedOnThisDate.Any())
            {
                var time = entitiesCreatedOnThisDate
                    .Max(x => TimeOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

                var mapPersonTasts = entitiesCreatedOnThisDate
                    .Select(async x =>
                    {
                        var person = await x.GetPersonAsync(cancellationToken);

                        return MapPersonToDto(person);
                    });

                var entitiesInfo = (await Task.WhenAll(mapPersonTasts)).OrderBy(x => x.Fullname);

                var participantsCreatedEvent = new TimelineDateEventDTO(time, TimelineEventType.PARTICIPANT_CREATED, null, entitiesInfo);

                return participantsCreatedEvent;
            }

            return null;
        }

        private static async Task<List<TimelineDateEventDTO>> GetTasksOnDateAsync(DateOnly date, IEnumerable<TaskEntity> tasks, CancellationToken cancellationToken = default)
        {
            var events = new List<TimelineDateEventDTO>();

            var entitiesCreatedOnThisDate = tasks
                .Where(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()) == date);

            if (entitiesCreatedOnThisDate.Any())
            {
                var entitiesGroupedByCreator = entitiesCreatedOnThisDate
                    .GroupBy(x => x.CreatorId);

                foreach (var group in entitiesGroupedByCreator)
                {
                    var entitiesCreatedByThisUser = group.ToArray();

                    var person = await entitiesCreatedByThisUser.First().GetCreatorAsync(cancellationToken);

                    var userTime = entitiesCreatedByThisUser
                        .Max(x => TimeOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

                    var entitiesInfo = entitiesCreatedByThisUser
                        .OrderByDescending(x => x.CreatedAt)
                        .Select(x => new
                        {
                            x.Id,
                            x.Title,
                        });

                    events.Add(new TimelineDateEventDTO(userTime, TimelineEventType.TASK_CREATED, MapPersonToDto(person), entitiesInfo));
                }
            }

            return events;
        }

        private static async Task<List<TimelineDateEventDTO>> GetDiscussionsOnDateAsync(DateOnly date, IEnumerable<DiscussionMessage> discussions, CancellationToken cancellationToken = default)
        {
            var events = new List<TimelineDateEventDTO>();

            var entitiesCreatedOnThisDate = discussions
                .Where(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()) == date);

            if (entitiesCreatedOnThisDate.Any())
            {
                var entitiesGroupedByCreator = entitiesCreatedOnThisDate
                    .GroupBy(x => x.CreatorId);

                foreach (var group in entitiesGroupedByCreator)
                {
                    var entitiesCreatedByThisUser = group.ToArray();

                    var person = await entitiesCreatedByThisUser.First().GetCreatorAsync(cancellationToken);

                    var userTime = entitiesCreatedByThisUser
                        .Max(x => TimeOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

                    var entitiesInfo = entitiesCreatedByThisUser
                        .OrderByDescending(x => x.CreatedAt)
                        .Select(x => new
                        {
                            x.Message,
                        });

                    events.Add(new TimelineDateEventDTO(userTime, TimelineEventType.DISCUSSION_CREATED, MapPersonToDto(person), entitiesInfo));
                }
            }

            return events;
        }

        private static async Task<List<TimelineDateEventDTO>> GetDocumentsOnDateAsync(DateOnly date, IEnumerable<Document> documents, CancellationToken cancellationToken = default)
        {
            var events = new List<TimelineDateEventDTO>();

            var entitiesCreatedOnThisDate = documents
                .Where(x => DateOnly.FromDateTime(x.CreatedAt.ToLocalTime()) == date);

            if (entitiesCreatedOnThisDate.Any())
            {
                var entitiesGroupedByCreator = entitiesCreatedOnThisDate
                    .GroupBy(x => x.CreatorId);

                foreach (var group in entitiesGroupedByCreator)
                {
                    var entitiesCreatedByThisUser = group.ToArray();

                    var person = await entitiesCreatedByThisUser.First().GetCreatorAsync(cancellationToken);

                    var userTime = entitiesCreatedByThisUser
                        .Max(x => TimeOnly.FromDateTime(x.CreatedAt.ToLocalTime()));

                    var entitiesInfo = entitiesCreatedByThisUser
                        .OrderByDescending(x => x.CreatedAt)
                        .Select(x => new
                        {
                            x.Title,
                            FileExtension = Path.GetExtension(x.Filename),
                        });

                    events.Add(new TimelineDateEventDTO(userTime, TimelineEventType.DOCUMENT_CREATED, MapPersonToDto(person), entitiesInfo));
                }
            }

            return events;
        }

        private static PersonDTO MapPersonToDto(IPersonDetails person) => new(person.Guid, person.FullName, person.AvatarUrl?.ToString());
    }
}
