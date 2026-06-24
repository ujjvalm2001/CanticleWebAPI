using CanticleWEB.Application.DTOs.FieldOfficer.DashBoard;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces.FieldOfficer.Dashboard
{
    public interface IIndentDashBoardService
    {

        Task<List<IndentDashBoard>> GetAllIndentAsync(int foCode, int compId);
        Task<List<IndentDashBoard>> GetPendingIndentUserWiseAsync(int foCode, int compId);

        Task<List<IndentDashBoard>> GetApprovedIndentUserWiseAsync(int foCode, int compId);

        Task<List<IndentDashBoard>> GetRejectedIndentUserWiseAsync(int foCode, int compId);
    }
}
