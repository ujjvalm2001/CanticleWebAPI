using CanticleWEB.Application.DTOs.FieldOfficer.DashBoard;
using CanticleWEB.Domain.Models.FieldOfficer.Dashboard;

namespace CanticleWEB.Application.Interfaces.FieldOfficer.Dashboard
{
    public interface IIndentDashBoardRepository
    {
        Task<List<IndentDashBoardDto>> GetAllIndentAsync(int foCode, int compId);
        Task<List<IndentDashBoardDto>> GetPendingIndentUserWiseAsync(int foCode, int compId);

        Task<List<IndentDashBoardDto>> GetApprovedIndentUserWiseAsync(int foCode, int compId);

        Task<List<IndentDashBoardDto>> GetRejectedIndentUserWiseAsync(int foCode, int compId);
    }
}
