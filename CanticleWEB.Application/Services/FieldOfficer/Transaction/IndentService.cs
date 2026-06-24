using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Services.FieldOfficer.Transaction
{
    public class IndentService : IIndentService
    {
        private readonly IIndentRepository _indentRepository;

        public IndentService(IIndentRepository indentRepository)
        {
            _indentRepository = indentRepository;
        }

        public async Task<List<PendingIndent>> GetPendingIndentAsync(PendingIndentRequest request)
        {
            var pendingIndents = await _indentRepository.GetPendingIndentAsync( request.Month, request.Year, request.BranchCode, request.UnitCode, request.CompanyId);

            return pendingIndents.Select(pi => new PendingIndent
            {
                IndentNumber = pi.IndentNumber,
                IndentForUnit = pi.IndentForUnit,
                IndentMonth = pi.IndentMonth,
                IndentYear = pi.IndentYear,
                BranchCode = pi.BranchCode,
                BranchName = pi.BranchName,
                UnitCode = pi.UnitCode,
                UnitName = pi.UnitName,
                BillingCategory = pi.BillingCategory,
                Status = pi.Status
            }).ToList();
        }


        public async Task<List<Indent>> GetPenidngIndentDetailsAsync(int compId, int pendingIndentNo)
        {
            return await _indentRepository.GetPenidngIndentDetailsAsync(compId, pendingIndentNo);
        }


        public async Task<int> CreateIndentAsync(IndentRequest request)
        {
            return await _indentRepository.InsertIndentAsync(MapToDomain(request));
        }

        public async Task<int> UpdateIndentAsync(IndentRequest request)
        {
            return await _indentRepository.UpdateIndentAsync(MapToDomain(request));
        }

        private static Indent MapToDomain(IndentRequest r)
        {
            return new Indent
            {
                CompanyId = r.CompanyId,
                IndentBy = r.IndentBy,
                BranchCode = r.BranchCode,
                UnitCode = r.UnitCode,
                IndentMonth = r.IndentMonth,
                IndentYear = r.IndentYear,
                IndentDate = r.IndentDate,
                BillingCategory = r.BillingCategory,
                IndentNumber = r.PendingIndentNo,
                Items = r.Items.Select(i => new IndentItem
                {
                    PartCode = i.PartCode,
                    ItemCode = i.ItemCode,
                    SizeCode = i.SizeCode,
                    ColorCode = i.ColorCode,
                    MakeCode = i.MakeCode,
                    MUCode = i.MUCode,
                    Qty = i.Quantity,
                    Remark = i.Remark
                }).ToList()
            };
        }





    }
   
 }
