using CanticleWEB.Application.DTOs.FieldOfficer.Master;
using CanticleWEB.Application.Interfaces.FieldOfficer.Master;
using CanticleWEB.Application.Requests.FieldOfficer.Master;
using CanticleWEB.Domain.Models.FieldOfficer.Master;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Services.FieldOfficer.Master
{
    public class MasterService : IMasterService
    {
        private readonly IMasterRepository _repository;

        public MasterService(IMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Item>> GetItemsAsync(int compId)
        {
            var items = await _repository.GetItemsAsync(compId);
            return items.Select(i => new Item
            {
                ItemCode = i.ItemCode,
                ItemName = i.ItemName,
                ItemGroupCode = i.ItemGroupCode,
                SacId = i.SacId
            }).ToList();
        }

        public async Task<List<Unit>> GetUnitsAsync(int compId)
        {
            var items = await _repository.GetUnitsAsync(compId);
            return items.Select(i => new Unit
            {
                UnitCode = i.UnitCode,
                UnitName = i.UnitName,
                BranchCode = i.BranchCode,
                CompanyId = i.CompanyId
            }).ToList();
        }



        public async Task<List<Size>> GetSizesAsync(int compId, SizeRequest request)
        {
            var sizes = await _repository.GetSizesAsync(compId, request.ItemCode);
            return sizes.Select(s => new Size
            {
                SizeCode = s.SizeCode,
                SizeName = s.SizeName
            }).ToList();
        }

        public async Task<List<Color>> GetColorsAsync(int compId, ColorRequest request)
        {
            var colors = await _repository.GetColorsAsync(compId, request.ItemCode, request.SizeCode);
            return colors.Select(c => new Color
            {
                ColorCode = c.ColorCode,
                ColorName = c.ColorName
            }).ToList();
        }

        public async Task<List<Make>> GetMakesAsync(int compId, MakeRequest request)
        {
            var makes = await _repository.GetMakesAsync(compId, request.ItemCode, request.SizeCode, request.ColorCode);
            return makes.Select(m => new Make
            {
                MakeCode = m.MakeCode,
                MakeName = m.MakeName
            }).ToList();
        }

        public async Task<List<MeasureUnit>> GetMeasureUnitsAsync(int compId, MeasureUnitRequest request)
        {
            var measures = await _repository.GetMeasureUnitsAsync(compId, request.ItemCode, request.SizeCode, request.ColorCode, request.MakeCode);
            return measures.Select(m => new MeasureUnit
            {
                MeasureUnitCode = m.MeasureUnitCode,
                MeasureUnitName = m.MeasureUnitName
            }).ToList();
        }
    }
}
