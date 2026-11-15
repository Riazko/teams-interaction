using System.Text.Json;
using TeamProject.Domain.Events;
using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.Project;
using TeamProject.Domain.ValueObjects.ProjectInstance;
using TeamProject.Domain.ValueObjects.Student;
using TeamProject.Domain.ValueObjects.Subgroup;
using TeamProject.Domain.ValueObjects.User;
using TeamProject.Modules.Teams.Contract;
using TeamProject.Shared.EventBus;

namespace TeamProject.App.Modules
{
    public class TeamsModule(IEventBus eventBus, ILogger<TeamsModule> logger) : ITeamsModule
    {
        public async Task<bool> UpdateSubgroupAsync(string payload, CancellationToken cancellationToken = default)
        {
            try
            {
                var updates = new List<SubgroupUpdateReceived>();
                var deletions = new List<SubgroupDeleteReceived>();

                using JsonDocument jsonDoc = JsonDocument.Parse(payload);

                if (jsonDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonSubgroup in jsonDoc.RootElement.EnumerateArray())
                    {
                        SubgroupId subgroupId = new(jsonSubgroup.GetProperty("id").GetInt32());
                        bool isAccepted = jsonSubgroup.GetProperty("accepted").GetBoolean();

                        if (isAccepted)
                        {

                            ThematicGroupId thematicGroupId;

                            if (jsonSubgroup.TryGetProperty("lkpId", out var jsonLkpId))
                            {
                                thematicGroupId = new(jsonLkpId.GetInt32());
                            }
                            else
                            {
                                thematicGroupId = new(jsonSubgroup.GetProperty("emoloyersId").GetInt32());
                            }

                            InstanceNumber instanceNumber = new(jsonSubgroup.GetProperty("innerNumber").GetInt32());

                            EduYear eduYear = new(jsonSubgroup.GetProperty("eduyear").GetInt32());
                            EduTerm eduTerm = new(jsonSubgroup.GetProperty("term").GetInt32());

                            TeacherKey? curatorId = null;

                            if (jsonSubgroup.GetProperty("teacherId").ValueKind == JsonValueKind.String)
                            {
                                curatorId = new TeacherKey(jsonSubgroup.GetProperty("teacherId").GetString() ?? throw new NullReferenceException("TeacherId is null"));
                            }

                            var students = new List<SubgroupUpdateReceived.StudentDTO>();

                            if (jsonSubgroup.GetProperty("students").ValueKind == JsonValueKind.Array)
                            {
                                foreach (var jsonStudent in jsonSubgroup.GetProperty("students").EnumerateArray())
                                {
                                    StudentId studentId = new(jsonStudent.GetProperty("studentId").GetString() ?? throw new NullReferenceException("Student id is null"));
                                    StudentGroupId groupId = new(jsonStudent.GetProperty("groupId").GetString() ?? throw new NullReferenceException("Student groupId is null"));
                                    string groupName = jsonStudent.GetProperty("groupName").GetString() ?? throw new NullReferenceException("Student group name is null");
                                    string? runpId = jsonStudent.GetProperty("runpUid").GetString();

                                    students.Add(new SubgroupUpdateReceived.StudentDTO(studentId, groupId, groupName, runpId));
                                }
                            }

                            updates.Add(new SubgroupUpdateReceived(subgroupId, new EduPeriod(eduYear, eduTerm), thematicGroupId, instanceNumber, curatorId, students));
                        }
                        else
                        {
                            deletions.Add(new SubgroupDeleteReceived(subgroupId));
                        }
                    }

                    await Task.WhenAll(updates.Select(x => eventBus.PublishAsync(x, cancellationToken)));
                    await Task.WhenAll(deletions.Select(x => eventBus.PublishAsync(x, cancellationToken)));
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обработать пакет с данными об обновлениях подгрупп");

                return false;
            }
        }

        public async Task<bool> DeleteSubgroupAsync(string payload, CancellationToken cancellationToken = default)
        {
            try
            {
                var deletions = new List<SubgroupDeleteReceived>();

                using JsonDocument jsonDoc = JsonDocument.Parse(payload);

                if (jsonDoc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var jsonSubgroup in jsonDoc.RootElement.EnumerateArray())
                    {
                        var subgroupId = new SubgroupId(jsonSubgroup.GetProperty("id").GetInt32());

                        deletions.Add(new SubgroupDeleteReceived(subgroupId));
                    }

                    await Task.WhenAll(deletions.Select(x => eventBus.PublishAsync(x, cancellationToken)));
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Не удалось обработать пакет с данными об удаленных подгруппах");

                return false;
            }
        }
    }
}
