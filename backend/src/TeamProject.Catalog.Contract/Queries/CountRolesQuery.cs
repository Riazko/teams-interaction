using TeamProject.Catalog.Contract.Queries.Enums;
using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Catalog.Contract.Queries
{
    public class CountRolesQuery(EduPeriod eduPeriod, ProjectInstanceStatusFilter projectInstanceStatus) : AbstractCatalogFiltersQuery(eduPeriod, projectInstanceStatus)
    {

    }
}
