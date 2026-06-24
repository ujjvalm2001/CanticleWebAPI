using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces.FieldOfficer.Transaction
{
    public interface IIndentRepository
    {
      

        Task<int> InsertIndentAsync(Indent indent);
        Task<int> UpdateIndentAsync(Indent indent);
        Task<List<Indent>> GetPenidngIndentDetailsAsync(int compId, int pendingIndentNo);

        Task<List<PendingIndentDto>> GetPendingIndentAsync(int month, int year, int branchCode, int unitCode, int compId);

    }
}
