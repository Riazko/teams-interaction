using TeamProject.Domain.ValueObjects.Period;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Catalog.Contract.Queries
{
    public record CountCatalogQuery(EduPeriod EduPeriod, UserGuid? OnlyForUserId);
}
