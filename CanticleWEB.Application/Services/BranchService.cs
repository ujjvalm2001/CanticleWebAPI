using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Services
{
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branchRepository;
        public BranchService(IBranchRepository branchRepository)
        {
            _branchRepository = branchRepository;
        }
        public async Task<List<Branch>> GetUserBranchAsync(int userId, int compId, string userRole)
        {
            var Branches = await _branchRepository.GetUserBranchAsync(userId,compId,userRole);

            return Branches.Select(c => new Branch
            {
                BranchCode = c.BranchCode,
                BranchName = c.BranchName,
                BranchAddress = c.BranchAddress,

                City = c.City,
                PinCode = c.PinCode
            }).ToList();
        }

        public async Task<List<BranchStock>> GetBranchStockAsync(int compId, BranchStockRequest request)
        {
            var stockList = await _branchRepository.GetBranchStockAsync(compId, request);

            return stockList.Select(s => new BranchStock
            {
                ItemCode = s.ItemCode,
                ItemName = s.ItemName,
                SizeCode = s.SizeCode,
                SizeName = s.SizeName,
                ColorCode = s.ColorCode,
                ColorName = s.ColorName,
                TotalQty = s.TotalQty,
                PartCodeNo = s.PartCodeNo,
                MakeCode = s.MakeCode,
                MakeName = s.MakeName,
                MeasureUnitCode = s.MeasureUnitCode,
                MeasureUnitName = s.MeasureUnitName,
                IssueRate = s.IssueRate
            }).ToList();
        }
    }

  
    }
