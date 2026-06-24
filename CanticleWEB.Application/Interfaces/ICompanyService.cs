using CanticleWEB.Application.DTOs;
using CanticleWEB.Domain.Models;

namespace CanticleWEB.Application.Interfaces;

public interface ICompanyService
{
    Task<List<Company>> GetCompaniesByUserAsync(string userId, int compId);
}
