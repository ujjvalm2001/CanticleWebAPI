using CanticleWEB.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces
{
    public interface ICompanyRepository
    {
        Task<List<CompanyDto>> GetCompaniesByUserAsync(string userId, int CompId);
    }
}
