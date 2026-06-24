using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Requests;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces
{
    public interface IBranchRepository
    {
        Task<List<BranchDto>> GetUserBranchAsync(int userId, int compId, string userRole);


        Task<List<BranchStockDto>> GetBranchStockAsync(int compId, BranchStockRequest request);
    }
}
