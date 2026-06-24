using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Application.Services;
using CanticleWEB.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces
{
    public interface IBranchService
    {
        Task<List<Branch>> GetUserBranchAsync(int userId, int compId, string userRole);
        Task<List<BranchStock>> GetBranchStockAsync(int compId, BranchStockRequest request);
    }
}
