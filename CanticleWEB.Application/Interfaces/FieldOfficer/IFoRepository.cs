using CanticleWEB.Application.DTOs.FieldOfficer;
using CanticleWEB.Domain.Models.FieldOfficer;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;

namespace CanticleWEB.Application.Interfaces.FieldOfficer;

public interface IFoRepository
{
    Task<FoLogin?> CheckIsFoLoginAsync(int userId, int compId);

    Task<FoDashboardDataDto> GetFoDashBoardDataAsync( int compId, int foCode, int branchCode);

}
