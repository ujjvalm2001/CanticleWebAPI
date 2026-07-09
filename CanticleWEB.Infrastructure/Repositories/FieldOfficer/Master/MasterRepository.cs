using CanticleWEB.Application.DTOs.FieldOfficer.Master;
using CanticleWEB.Application.Interfaces.FieldOfficer.Master;
using CanticleWEB.Domain.Models.FieldOfficer.Master;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CanticleWEB.Infrastructure.Repositories.FieldOfficer.Master
{
    public class MasterRepository : IMasterRepository
    {
        private readonly DapperContext _context;
        public MasterRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<List<ItemDto>> GetItemsAsync(int compId)
        {
            using var conn = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompID", compId);

            var items = await conn.QueryAsync<ItemDto>("SelectItemForItemRateSP", parameters, commandType: System.Data.CommandType.StoredProcedure);
            return items.ToList();
        }


        public async Task<List<UnitDto>> GetUnitsAsync(int compId)
        {
            using var conn = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompID", compId);

            var items = await conn.QueryAsync<UnitDto>("SelectItemForItemRateSP", parameters, commandType: System.Data.CommandType.StoredProcedure);
            return items.ToList();
        }


        public async Task<List<SizeDto>> GetSizesAsync(int compId, int itemCode)
        {
            using var conn = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompID", compId);
            parameters.Add("@ItemCode", itemCode);

            var sizes = await conn.QueryAsync<SizeDto>("SelectSizeForItemRateSP", parameters, commandType: System.Data.CommandType.StoredProcedure);
            return sizes.ToList();
        }

        public async Task<List<ColorDto>> GetColorsAsync(int compId, int itemCode, int sizeCode)
        {
            using var conn = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompID", compId);
            parameters.Add("@ItemCode", itemCode);
            parameters.Add("@SizeCode", sizeCode);

            var colors = await conn.QueryAsync<ColorDto>("SelectColorForItemRateSP", parameters, commandType: System.Data.CommandType.StoredProcedure);
            return colors.ToList();
        }

        public async Task<List<MakeDto>> GetMakesAsync(int compId, int itemCode, int sizeCode, int colorCode)
        {
            using var conn = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompID", compId);
            parameters.Add("@ItemCode", itemCode);
            parameters.Add("@SizeCode", sizeCode);
            parameters.Add("@ColorCode", colorCode);

            var makes = await conn.QueryAsync<MakeDto>("SelectMakeForItemRateSPNew", parameters, commandType: System.Data.CommandType.StoredProcedure);
            return makes.ToList();
        }

        public async Task<List<MeasureUnitDto>> GetMeasureUnitsAsync(int compId, int itemCode, int sizeCode, int colorCode, int makeCode)
        {
            using var conn = _context.CreateConnection();
            var parameters = new DynamicParameters();
            parameters.Add("@CompID", compId);
            parameters.Add("@ItemCode", itemCode);
            parameters.Add("@SizeCode", sizeCode);
            parameters.Add("@ColorCode", colorCode);
            parameters.Add("@MakeCode", makeCode);

            var measures = await conn.QueryAsync<MeasureUnitDto>("SelectMeasureUnitForItemRateSPNew", parameters, commandType: System.Data.CommandType.StoredProcedure);
            return measures.ToList();
        }
    }
}
