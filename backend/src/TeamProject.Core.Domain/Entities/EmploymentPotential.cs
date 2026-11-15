namespace TeamProject.Core.Domain.Entities
{
    public enum EmploymentPotential
    {
        NotSet = 0,
        Employed = 1,
        Candidate = 2,
        FurtherCooperation = 3,
        NotRecommended = 4,
    }

    public static class EmploymentPotentialExtensions
    {
        public static string? GetTitle(this EmploymentPotential value)
        {
            return value switch
            {
                EmploymentPotential.Employed => "Уже работает у нас",
                EmploymentPotential.Candidate => "Готовы рассмотреть для дальнейшего трудоустройства",
                EmploymentPotential.FurtherCooperation => "Предложено дальнейшее взаимодействие",
                EmploymentPotential.NotRecommended => "Не рекомендую к трудоустройству",
                _ => null,
            };
        }
    }
}
