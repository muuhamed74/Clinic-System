using AutoMapper;
using Clinic.Domain.DTOs.Appointments;
using Clinic.Domain.Entites;
using Clinic.Domain.Enums;
using Clinic.Domain.Repositories;
using Clinic.Domain.Specifications.Clinic.Specifications;
using Clinic.Domain.Specifications.Clinic.Specifications.Appointmnts_Spec;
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
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHubContext<AppointmentsCreateHub> _hubContext;

        public AppointmentService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHubContext<AppointmentsCreateHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _hubContext = hubContext;
        }

        public async Task<AppointmentResultDto> CreateAsync(CreateAppointmentDto dto)
        {
            var queueSpec = new AppointmentQueueSpec(dto.DoctorId, dto.AppointmentDateTime);
            var todayCount = await _unitOfWork.Reposit<Appointment>().GetCountWithSpecAsync(queueSpec);

            var queueNumber = todayCount + 1;

            var repoPatient = _unitOfWork.Reposit<Patient>();
            var patient = await repoPatient.GetByIdAsync(dto.PatientId);
            if (patient == null) throw new KeyNotFoundException("Patient not found");



            var discountAmount = dto.OriginalFee * (dto.DiscountPercentage / 100m);
            var finalFee = dto.OriginalFee - discountAmount;

            var visitRemaining = dto.PaidAmount - finalFee;
            patient.Balance += visitRemaining;

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                AppointmentDateTime = DateTime.SpecifyKind(dto.AppointmentDateTime, DateTimeKind.Utc),
                Type = dto.Type,
                QueueNumber = todayCount + 1,
                Status = AppointmentStatus.Waiting
            };

            await _unitOfWork.Reposit<Appointment>().AddAsync(appointment);
            await _unitOfWork.CompleteAsync();

            var discount = dto.OriginalFee * (dto.DiscountPercentage / 100m);

            var invoice = new Invoice
            {
                AppointmentId = appointment.Id,
                OriginalAmount = dto.OriginalFee,
                Discount = discount,
                PaidAmount = dto.PaidAmount
            };

            await _unitOfWork.Reposit<Invoice>().AddAsync(invoice);

            repoPatient.Update(patient);

            await _unitOfWork.CompleteAsync();

            var resultDto = _mapper.Map<AppointmentResultDto>(appointment);

            await _hubContext.Clients.All.SendAsync("AppointmentCreated",resultDto);

            return resultDto;
        }



        public async Task<IReadOnlyList<AppointmentListDto>> GetTodayAppointmentsAsync()
        {
            var spec = new AppointmentTableSpec(DateTime.UtcNow);
            var appointments = await _unitOfWork.Reposit<Appointment>() .ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<AppointmentListDto>>(appointments);

            var total = data.Count;
            var completed = data.Count(a => a.Status == AppointmentStatus.Completed);
            var waiting = data.Count(a => a.Status == AppointmentStatus.Waiting);

            foreach (var item in data)
            {
                item.TotalAppointments = total;
                item.CompletedAppointments = completed;
                item.WaitingAppointments = waiting;
            }

            return data;

        }


        public async Task<IReadOnlyList<AppointmentListDto>> GetAppointmentsByMonthAsync(int year, int month)
        {
            var spec = new AppointmentsByMonthSpec(year, month);
            var appointments = await _unitOfWork.Reposit<Appointment>().ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<AppointmentListDto>>(appointments);

            var total = data.Count;
            var completed = data.Count(a => a.Status == AppointmentStatus.Completed);
            var waiting = data.Count(a => a.Status == AppointmentStatus.Waiting);

            foreach (var item in data)
            {
                item.TotalAppointments = total;
                item.CompletedAppointments = completed;
                item.WaitingAppointments = waiting;
            }

            return data;
        }



        public async Task<AppointmentResultDto> MarkAsCompletedAsync(int appointmentId)
        {
            var appointment = await _unitOfWork.Reposit<Appointment>().GetByIdAsync(appointmentId);
            if (appointment == null) throw new KeyNotFoundException("Appointment not found");

            appointment.Status = AppointmentStatus.Completed;

            _unitOfWork.Reposit<Appointment>().Update(appointment);
            await _unitOfWork.CompleteAsync();

            var dto = _mapper.Map<AppointmentResultDto>(appointment);

            await _hubContext.Clients.All.SendAsync("AppointmentUpdated", dto);

            return dto;
        }

        public async Task<AppointmentResultDto> CancelAppointmentAsync(int appointmentId)
        {
            var appointment = await _unitOfWork.Reposit<Appointment>().GetByIdAsync(appointmentId);
            if (appointment == null) throw new KeyNotFoundException("Appointment not found");

            _unitOfWork.Reposit<Appointment>().Delete(appointment);
            await _unitOfWork.CompleteAsync();

            var dto = _mapper.Map<AppointmentResultDto>(appointment);

            await _hubContext.Clients.All.SendAsync("AppointmentDeleted", dto);

            return dto;
        }

        public async Task<IReadOnlyList<AppointmentListDto>> GetAppointmentsByDayAsync(DateTime date)
        {
            var utcDate = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            var spec = new AppointmentsByDaySpec(utcDate);
            var appointments = await _unitOfWork.Reposit<Appointment>().ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<AppointmentListDto>>(appointments);


            var total = data.Count;
            var completed = data.Count(a => a.Status == AppointmentStatus.Completed);
            var waiting = data.Count(a => a.Status == AppointmentStatus.Waiting);

            foreach (var item in data)
            {
                item.TotalAppointments = total;
                item.CompletedAppointments = completed;
                item.WaitingAppointments = waiting;
            }

            return data;
        }





    }
}
