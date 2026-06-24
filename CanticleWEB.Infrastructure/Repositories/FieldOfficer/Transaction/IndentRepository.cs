using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using CanticleWEB.Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace CanticleWEB.Infrastructure.Repositories.FieldOfficer.Transaction
{
    public class IndentRepository : IIndentRepository
    {
        private readonly DapperContext _context;

        public IndentRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<List<PendingIndentDto>> GetPendingIndentAsync(int month, int year, int branchCode, int unitCode, int compId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@Month", month);
                parameters.Add("@Year", year);
                parameters.Add("@BranchCode", branchCode);
                parameters.Add("@UnitCode", unitCode);
                parameters.Add("@CompId", compId);

                var result = await connection.QueryAsync<PendingIndentDto>(
                    "GetAllPendingIndent",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching pending indent list", ex);
            }
        }



        public async Task<List<Indent>> GetPenidngIndentDetailsAsync(int compId, int pendingIndentNo)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var parameters = new DynamicParameters();
                parameters.Add("@IndentNo", pendingIndentNo);
                parameters.Add("@CompId", compId);

                var PendingIndentData = new Dictionary<int, Indent>();

                await connection.QueryAsync<Indent, IndentItem, Indent>(
                    "GetAllPendingIndentItemDetais",
                    (indent, item) =>
                    {
                        var key = indent.IndentNumber ?? 0;

                        if (!PendingIndentData.TryGetValue(key, out var existingIndent))
                        {
                            existingIndent = indent;
                            existingIndent.Items = new List<IndentItem>();
                            PendingIndentData.Add(key, existingIndent);
                        }

                        if (item != null)
                        {
                            existingIndent.Items.Add(item);
                        }

                        return existingIndent;
                    },
                    parameters,
                    splitOn: "PartCode",
                    commandType: CommandType.StoredProcedure
                );

                return PendingIndentData.Values.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching pending indentDetails list", ex);
            }
        }


        public async Task<int> InsertIndentAsync(Indent indent)
        {
            using var connection = _context.CreateConnection();
            var param = BuildParameters(indent, false);

            await connection.ExecuteAsync(
                "usp_FO_InsertIndentItemFotoBranch",
                param,
                commandType: CommandType.StoredProcedure);

            return param.Get<int>("@IndentNumber");
        }

        public async Task<int> UpdateIndentAsync(Indent indent)
        {
            using var connection = _context.CreateConnection();
            var param = BuildParameters(indent, true);

            await connection.ExecuteAsync(
                "usp_FO_UpdateIndentItemFotoBranch",
                param,
                commandType: CommandType.StoredProcedure);

            return param.Get<int>("@IndentNumber");
        }

        private DynamicParameters BuildParameters(Indent indent, bool isUpdate)
        {
            var dt = new DataTable();
            dt.Columns.Add("PartCode", typeof(string));
            dt.Columns.Add("ItemCode", typeof(int));
            dt.Columns.Add("SizeCode", typeof(int));
            dt.Columns.Add("ColorCode", typeof(int));
            dt.Columns.Add("MakeCode", typeof(int));
            dt.Columns.Add("MUCode", typeof(int));
            dt.Columns.Add("Quantity", typeof(decimal));
            dt.Columns.Add("Remark", typeof(string));

            foreach (var item in indent.Items)
            {
                dt.Rows.Add(
                    item.PartCode,
                    item.ItemCode,
                    item.SizeCode,
                    item.ColorCode,
                    item.MakeCode,
                    item.MUCode,
                    item.Qty,
                    item.Remark
                );
            }

            var param = new DynamicParameters();

            if (isUpdate)
                param.Add("@PendingIndentNO", indent.IndentNumber);

            param.Add("@CompanyID", indent.CompanyId);
            param.Add("@IndentBy", indent.IndentBy);
            param.Add("@BranchCode", indent.BranchCode);
            param.Add("@IndentMonth", indent.IndentMonth);
            param.Add("@IndentYear", indent.IndentYear);
            param.Add("@IndentDate", indent.IndentDate);
            param.Add("@BillingCat", indent.BillingCategory);
            param.Add("@UnitCode", indent.UnitCode);
            param.Add("@Items", dt, DbType.Object);
            param.Add("@IndentNumber", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return param;
        }
    }
}
