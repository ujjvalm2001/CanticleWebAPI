using CanticleWEB.Application.DTOs.FieldOfficer;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer;

namespace CanticleWEB.Application.Interfaces.FieldOfficer;

public interface IFoService
{
    Task<FoLoginCheckDto> CheckIsFoLoginAsync(int userId, int compId);

   
    Task<FoDashboard> GetFoDashBoardDataAsync( int compId, int foCode, int branchCode);
}
