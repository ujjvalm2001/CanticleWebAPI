using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Interfaces.FieldOfficer.Transaction
{
    public interface IIndentService
    {
     
        Task<int> CreateIndentAsync(IndentRequest request);
        Task<int> UpdateIndentAsync(IndentRequest request);

        Task<List<Indent>> GetPenidngIndentDetailsAsync(int compId, int pendingIndentNo);
        Task<List<PendingIndent>> GetPendingIndentAsync(PendingIndentRequest request);

    }
}
