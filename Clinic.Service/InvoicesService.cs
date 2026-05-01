using AutoMapper;
using Clinic.Domain.DTOs.Invoices;
using Clinic.Domain.Entites;
using Clinic.Domain.Repositories;
using Clinic.Domain.Specifications.Clinic.Specifications.Invoices_Spec;
using Clinic.Service.Hubs;
using Microsoft.AspNetCore.SignalR;
using Service_Abstraction;
using Service_Abstraction.Generic_Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Service
{
    public class InvoicesService : IInvoicesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public InvoicesService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }





        public async Task<Pagination<InvoiceDto>> GetAllAsync(InvoiceSpecParams specParams)
        {
            var dataSpec = new InvoiceWithPaginationSpec(specParams);
            var countSpec = new InvoiceCountSpec();

            var totalCount = await _unitOfWork
                .Reposit<Invoice>()
                .GetCountWithSpecAsync(countSpec);

            var invoices = await _unitOfWork
                .Reposit<Invoice>()
                .ListAsync(dataSpec);

            var data = _mapper.Map<IReadOnlyList<InvoiceDto>>(invoices);

            return new Pagination<InvoiceDto>(
                specParams.PageSize,
                specParams.PageIndex,
                data,
                totalCount
            );
        }



        public async Task<InvoiceResultDto> GetTodayInvoicesSummaryAsync()
        {
            var today = DateTime.UtcNow;
            var spec = new InvoiceByDaySpecification(today);
            var invoices = await _unitOfWork.Reposit<Invoice>().ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<InvoiceDto>>(invoices);

            return new InvoiceResultDto
            {
                Count = invoices.Count,
                TotalRevenue = invoices.Sum(i => i.PaidAmount),
                Data = data
            };
        }





        public async Task<InvoiceResultDto> GetInvoicesByDayAsync(DateTime day)
        {

            var spec = new InvoiceByDaySpecification(day);
            var invoices = await _unitOfWork.Reposit<Invoice>().ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<InvoiceDto>>(invoices);

            return new InvoiceResultDto
            {
                Count = invoices.Count,
                TotalRevenue = invoices.Sum(i => i.PaidAmount),
                Data = data
            };
        }

        public async Task<InvoiceResultDto> GetInvoicesByMonthAsync(int year, int month)
        {
            var spec = new InvoiceByMonthSpecification(year, month);
            var invoices = await _unitOfWork.Reposit<Invoice>().ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<InvoiceDto>>(invoices);

            return new InvoiceResultDto
            {
                Count = invoices.Count,
                TotalRevenue = invoices.Sum(i => i.PaidAmount),
                Data = data
            };
        }

    }
}
