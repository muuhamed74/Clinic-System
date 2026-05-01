using Clinic.Domain.DTOs.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
    public interface IAppointmentService
    {
         Task<AppointmentResultDto> CreateAsync(CreateAppointmentDto dto);
         Task<IReadOnlyList<AppointmentListDto>> GetTodayAppointmentsAsync();
         Task<IReadOnlyList<AppointmentListDto>> GetAppointmentsByMonthAsync(int year, int month);
        Task<AppointmentResultDto> MarkAsCompletedAsync(int appointmentId);
        Task<AppointmentResultDto> CancelAppointmentAsync(int appointmentId);
        Task<IReadOnlyList<AppointmentListDto>> GetAppointmentsByDayAsync(DateTime date);


        }
}
