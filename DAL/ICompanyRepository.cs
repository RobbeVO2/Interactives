using IA.Domain;

namespace IA.DAL;

public interface ICompanyRepository
{
    Company ReadCompanyByName(string name);
    void LinkLogo(string fileName, int companyId);
    Company CreateCompany(Company company);
}