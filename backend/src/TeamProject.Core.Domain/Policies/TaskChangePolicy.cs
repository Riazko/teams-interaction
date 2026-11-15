using TeamProject.Core.Domain.Entities;
using TeamProject.Core.Domain.Results;

namespace TeamProject.Core.Domain.Policies
{
    public class TaskChangePolicy
    {
        public ActionAvailabilityResult IsItPossibleToChangeTask(ProjectInstance projectInstance, TaskEntity task)
        {


            return ActionAvailabilityResult.Available();
        }
    }
}
