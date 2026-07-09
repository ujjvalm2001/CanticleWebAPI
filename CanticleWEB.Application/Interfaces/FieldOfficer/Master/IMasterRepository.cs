using CanticleWEB.Application.DTOs.FieldOfficer.Master;
using CanticleWEB.Domain.Models.FieldOfficer.Master;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces.FieldOfficer.Master
{
    public interface IMasterRepository
    {
        Task<List<ItemDto>> GetItemsAsync(int compId);

        Task<List<UnitDto>> GetUnitsAsync(int compId);


        Task<List<SizeDto>> GetSizesAsync(int compId, int itemCode);
        Task<List<ColorDto>> GetColorsAsync(int compId, int itemCode, int sizeCode);
        Task<List<MakeDto>> GetMakesAsync(int compId, int itemCode, int sizeCode, int colorCode);
        Task<List<MeasureUnitDto>> GetMeasureUnitsAsync(int compId, int itemCode, int sizeCode, int colorCode, int makeCode);
    }
}
