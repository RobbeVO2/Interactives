using IA.Domain;

namespace IA.BL;

public interface ICompanyManager
{
    Company GetCompanyByName(string name);

    void LinkLogoToCompany(string fileName, int companyId);

    Company AddCompany(string name, string logoFileName = null);
}