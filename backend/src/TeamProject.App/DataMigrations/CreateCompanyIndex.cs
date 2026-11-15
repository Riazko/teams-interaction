using TeamProject.App.BackgroundServices.DataMigration;
using TeamProject.Modules.Companies.Contract;

namespace TeamProject.App.DataMigrations
{
    public class CreateCompanyIndex(ICompaniesModule companiesModule) : IDataMigration
    {
        public string Id => "create_company_index";

        public async Task<bool> ExecuteAsync(CancellationToken cancellationToken)
        {
            await companiesModule.IndexCompaniesAsync(cancellationToken: cancellationToken);

            return true;
        }
    }
}
