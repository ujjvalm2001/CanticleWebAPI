using CanticleWEB.Application.DTOs;
using CanticleWEB.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces
{
    public interface IUnitRepository
    {
        Task<List<UnitDto>> GetUnitForBranch(int BranchCode, int compId);
    }
}
