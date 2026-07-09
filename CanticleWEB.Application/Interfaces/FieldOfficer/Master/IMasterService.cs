using CanticleWEB.Application.DTOs.FieldOfficer.Master;
using System.Collections.Generic;
using System.Threading.Tasks;
using CanticleWEB.Application.Requests.FieldOfficer.Master;
using CanticleWEB.Domain.Models.FieldOfficer.Master;

namespace CanticleWEB.Application.Interfaces.FieldOfficer.Master
{
    public interface IMasterService
    {
        Task<List<Item>> GetItemsAsync(int compId);

        Task<List<Unit>> GetUnitsAsync(int compId);


        Task<List<Size>> GetSizesAsync(int compId, SizeRequest request);
        Task<List<Color>> GetColorsAsync(int compId, ColorRequest request);
        Task<List<Make>> GetMakesAsync(int compId, MakeRequest request);
        Task<List<MeasureUnit>> GetMeasureUnitsAsync(int compId, MeasureUnitRequest request);
    }
}
