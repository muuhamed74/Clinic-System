using AutoMapper;
using Clinic.Domain.DTOs.Doctors;
using Clinic.Domain.Entites;
using Clinic.Domain.Repositories;
using Clinic.Domain.Specifications.Clinic.Specifications;
using Clinic.Domain.Specifications.Clinic.Specifications.Doctors;
using Clinic.Service.Hubs;
using Microsoft.AspNetCore.SignalR;
using Service_Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Service
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHubContext<DoctorsHub> _hubContext;

        public DoctorService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHubContext<DoctorsHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<DoctorDto> GetByUserIdAsync(string userId)
        {
            var spec = new DoctorByUserIdSpec(userId);

            var doctor = await _unitOfWork
                .Reposit<Doctor>()
                .GetEntityWithSpec(spec);
           
            if (doctor == null)
                throw new KeyNotFoundException("Doctor not found");

            return _mapper.Map<DoctorDto>(doctor);
        }


        //  public async Task<DoctorDto> CreateAsync(string userId, CreateDoctorDto dto)
        //{
        //    var exists = await _unitOfWork
        //        .Reposit<Doctor>()
        //        .AnyAsync(d => d.UserId == userId);

        //    if (exists)
        //        throw new InvalidOperationException("Doctor profile already exists");

        //    var doctor = _mapper.Map<Doctor>(dto);
        //        doctor.UserId = userId;

        //    await _unitOfWork.Reposit<Doctor>().AddAsync(doctor);
        //    await _unitOfWork.CompleteAsync();

        //    return _mapper.Map<DoctorDto>(doctor);
        //}

        public async Task<DoctorDto> UpdateAsync(string userId, DoctorUpdateDto dto)
        {
            var spec = new DoctorByUserIdSpec(userId);

            var doctor = await _unitOfWork
                .Reposit<Doctor>()
                .GetEntityWithSpec(spec);

            if (doctor == null)
                throw new KeyNotFoundException("Doctor not found");

            _mapper.Map(dto, doctor);

            _unitOfWork.Reposit<Doctor>().Update(doctor);
            await _unitOfWork.CompleteAsync();

            await _hubContext.Clients.All.SendAsync("DoctorUpdated",
                _mapper.Map<DoctorDto>(doctor));

            return _mapper.Map<DoctorDto>(doctor);
        }


        public async Task<IReadOnlyList<DoctorLookupDto>> GetDoctorsLookupAsync()
        {
            var doctors = await _unitOfWork
                .Reposit<Doctor>()
                .ListAllAsync();

            return doctors.Select(d => new DoctorLookupDto
            {
                Id = d.Id,
                FullName = d.FullName
            }).ToList();
        }
    }
}
