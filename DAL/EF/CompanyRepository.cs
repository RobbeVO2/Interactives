using IA.Domain;

namespace IA.DAL.EF;

public class CompanyRepository : ICompanyRepository
{
    private readonly IaDbContext _ctx;

    public CompanyRepository(IaDbContext ctx)
    {
        _ctx = ctx;
    }

    public Company ReadCompanyByName(string name)
    {
        return _ctx.Companies.SingleOrDefault(c => c.Name == name);
    }

    public void LinkLogo(string fileName, int companyId)
    {
        var company = _ctx.Companies.Find(companyId);
        if (company != null) company.LogoFileName = fileName;
    }

    public Company CreateCompany(Company company)
    {
        return _ctx.Companies.Add(company).Entity;
    }
}