using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class CompanyManager : ICompanyManager
{
    private readonly ICompanyRepository _repo;

    public CompanyManager(ICompanyRepository repo)
    {
        _repo = repo;
    }

    public Company GetCompanyByName(string name)
    {
        return _repo.ReadCompanyByName(name);
    }

    public void LinkLogoToCompany(string fileName, int companyId)
    {
        _repo.LinkLogo(fileName, companyId);
    }

    public Company AddCompany(string name, string logoFileName = null)
    {
        var company = new Company { Name = name, LogoFileName = logoFileName };
        return _repo.CreateCompany(company);
    }
}