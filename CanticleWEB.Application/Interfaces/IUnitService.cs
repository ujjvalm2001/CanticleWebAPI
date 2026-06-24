using CanticleWEB.Application.DTOs;
using CanticleWEB.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces
{
    public interface IUnitService
    {
        Task<List<Unit>> GetUnitForBranch(int branchCode, int compId);
    }
}
