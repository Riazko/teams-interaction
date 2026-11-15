using TeamProject.Modules.Companies.Contract.Models;

namespace TeamProject.Modules.Companies.Grains.Company
{
    [Alias("Company")]
    public interface ICompanyGrain : IGrainWithGuidKey, ICompany
    {
    }
}
