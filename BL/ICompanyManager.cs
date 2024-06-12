using IA.Domain;

namespace IA.BL;

public interface ICompanyManager
{
    Company GetCompanyByName(string name);
    void LinkLogoToCompany(string fileName, int companyId);
    
    // ReSharper disable once UnusedMethodReturnValue.Global
    Company AddCompany(string name, string logoFileName = null);
}