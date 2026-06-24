using CanticleWEB.Application.DTOs.FieldOfficer.DashBoard;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces.FieldOfficer.Dashboard;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Services.FieldOfficer.Dashboard
{
    public class IndentDashBoardService:IIndentDashBoardService
    {
        private readonly IIndentDashBoardRepository _indentDashBoardRepository;     

        public IndentDashBoardService(IIndentDashBoardRepository indentDashBoardRepository)
        {
            _indentDashBoardRepository = indentDashBoardRepository;
        }


        public async Task<List<IndentDashBoard>> GetAllIndentAsync(int foCode, int compId)
        {
            var pendingIndents = await _indentDashBoardRepository.GetAllIndentAsync(foCode, compId);

            return pendingIndents.Select(pi => new IndentDashBoard
            {
                IndentNumber = pi.IndentNumber,
                IndentBy = pi.IndentBy,
                Indentdate = pi.Indentdate,
                IndentStatus = pi.IndentStatus,
                BranchCode = pi.BranchCode,
                BranchName = pi.BranchName,
                UnitCode = pi.UnitCode,
                UnitName = pi.UnitName,
                ActionBy = pi.ActionBy,
                ActionDate = pi.ActionDate,
            }).ToList();
        }
        public async Task<List<IndentDashBoard>> GetPendingIndentUserWiseAsync(int foCode, int compId)
        {
            var pendingIndents = await _indentDashBoardRepository.GetPendingIndentUserWiseAsync(foCode,compId);

            return pendingIndents.Select(pi => new IndentDashBoard
            {
                IndentNumber = pi.IndentNumber,
                IndentBy = pi.IndentBy,
                Indentdate=pi.Indentdate,
                IndentStatus= pi.IndentStatus,
                BranchCode = pi.BranchCode,
                BranchName = pi.BranchName, 
                UnitCode = pi.UnitCode,
                UnitName = pi.UnitName
            }).ToList();
        }

        public async Task<List<IndentDashBoard>> GetApprovedIndentUserWiseAsync(int foCode, int compId)
        {
            var ApprovedIndent = await _indentDashBoardRepository.GetApprovedIndentUserWiseAsync(foCode, compId);

            return ApprovedIndent.Select(pi => new IndentDashBoard
            {
                IndentNumber = pi.IndentNumber,
                IndentBy = pi.IndentBy,
                Indentdate = pi.Indentdate,
                IndentStatus = pi.IndentStatus,
                BranchCode = pi.BranchCode,
                BranchName = pi.BranchName,
                UnitCode = pi.UnitCode,
                UnitName = pi.UnitName,
                ActionBy = pi.ActionBy,
                ActionDate = pi.ActionDate,
            }).ToList();
        }

        public async Task<List<IndentDashBoard>> GetRejectedIndentUserWiseAsync(int foCode, int compId)
        {
            var RejectedIndent = await _indentDashBoardRepository.GetRejectedIndentUserWiseAsync(foCode, compId);

            return RejectedIndent.Select(pi => new IndentDashBoard
            {
                IndentNumber = pi.IndentNumber,
                IndentBy = pi.IndentBy,
                Indentdate = pi.Indentdate,
                IndentStatus = pi.IndentStatus,
                BranchCode = pi.BranchCode,
                BranchName = pi.BranchName,
                UnitCode = pi.UnitCode,
                UnitName = pi.UnitName,
                ActionBy = pi.ActionBy,
                ActionDate = pi.ActionDate,
            }).ToList();
        }
    }
}
