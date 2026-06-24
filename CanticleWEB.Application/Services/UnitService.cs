using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Services
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _unitRepository;

        public UnitService(IUnitRepository unitRepository)
        {
            _unitRepository = unitRepository;
        }
        public async Task<List<Unit>> GetUnitForBranch(int branchCode, int compId)
        {
            var Units = await _unitRepository.GetUnitForBranch(branchCode, compId);

            return Units.Select(c => new Unit
            {
                UnitCode = c.UnitCode,
                ClientCode=c.ClientCode,
                UnitName = c.UnitName,
                UnitAddress = c.UnitAddress,
                State=c.State,
                City=c.City,
                PinCode=c.PinCode
            }).ToList();
        }
    }
    
}
