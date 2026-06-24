using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;

namespace CanticleWEB.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<List<Company>> GetCompaniesByUserAsync(string userId, int compId)
        {
            var companies = await _companyRepository.GetCompaniesByUserAsync( userId,compId);

            return companies.Select(c => new Company
            {
                CompID = c.CompID,
                CompName = c.CompName,
                CompAddress=c.CompAddress,
                State=c.State,
                City=c.City,
                PinCode=c.PinCode
            }).ToList();
        }
    }
}
