using CanticleWEB.Application.DTOs.FieldOfficer;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces.FieldOfficer;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer;

namespace CanticleWEB.Application.Services.FieldOfficer;

public class FoService : IFoService
{
    private readonly IFoRepository _foRepository;

    public FoService(IFoRepository foRepository)
    {
        _foRepository = foRepository;
    }

    public async Task<FoLoginCheckDto> CheckIsFoLoginAsync(int userId, int compId)
    {
        var domainResult = await _foRepository.CheckIsFoLoginAsync(userId, compId);

        if (domainResult == null)
        {
            return new FoLoginCheckDto
            {
                FoCode = 0, 
                CompId = compId,
                IsFoLogin = false,
                Message = "FO login does not exist"
            };
        }

        return new FoLoginCheckDto
        {
            FoCode = domainResult.ID,
            CompId = domainResult.CompId,
            IsFoLogin = true,
            Message = "This is Fo User!"
        };
    }

    public async Task<FoDashboard> GetFoDashBoardDataAsync( int compId, int foCode, int branchCode)
    {
        var dto = await _foRepository.GetFoDashBoardDataAsync(compId, foCode, branchCode);

        return new FoDashboard
        {
            TotalItem = dto.TotalItem,
            TotalStockValue = dto.TotalStockValue,
            LowStockCount = dto.LowStockCount,

            Items = dto.Items.Select(i => new LowStockItem
            {
                BranchCode = i.BranchCode,
                BranchName = i.BranchName,
                FoCode     =i.FoCode,
                FoName     =i.FoName,
                PartCode = i.PartCode,
                ItemCode = i.ItemCode,
                SizeCode = i.SizeCode,
                ColorCode = i.ColorCode,
                MakeCode = i.MakeCode,
                MUCode = i.MUCode,
                Qty = i.Qty
            }).ToList()
        };
    }




}
