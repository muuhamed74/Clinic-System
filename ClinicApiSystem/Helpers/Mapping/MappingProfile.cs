using AutoMapper;
using Clinic.Domain.DTOs.Appointments;
using Clinic.Domain.DTOs.Doctors;
using Clinic.Domain.DTOs.Invoices;
using Clinic.Domain.DTOs.Patients;
using Clinic.Domain.Entites;

namespace ClinicApiSystem.Helpers.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<PatientDto, Patient>().ReverseMap();

            CreateMap<Patient, PatientSearchDto>();


            CreateMap<Patient, PatientListDto>()
            .ForMember(d => d.PreviousAppointments, opt => opt.MapFrom(src =>
                src.Appointments.OrderByDescending(a => a.AppointmentDateTime)));


            CreateMap<Appointment, PatientAppointmentDto>()
           .ForMember(d => d.Date, opt => opt.MapFrom(src => src.AppointmentDateTime)) 
           .ForMember(d => d.Status, opt => opt.MapFrom(src => src.Status.ToString()));



            CreateMap<Appointment, AppointmentLookupDto>()
             .ForMember(d => d.DoctorName,
             o => o.MapFrom(s => s.Doctor.FullName));


            CreateMap<Doctor, DoctorDto>().ReverseMap();
            CreateMap<DoctorUpdateDto, Doctor>();
            CreateMap<CreateDoctorDto, Doctor>();


            CreateMap<Appointment, AppointmentListDto>()
            .ForMember(d => d.PatientName,
            o => o.MapFrom(s => s.Patient.FullName))
            .ForMember(d => d.PatientPhone,
            o => o.MapFrom(s => s.Patient.PhoneNumber))
            .ForMember(d => d.DoctorName,
            o => o.MapFrom(s => s.Doctor.FullName));
            CreateMap<Appointment, AppointmentDto>()
            .ForMember(dest => dest.PatientName,
            opt => opt.MapFrom(src => src.Patient.FullName));

            CreateMap<Appointment, AppointmentResultDto>()
            .ForMember(d => d.AppointmentId,
            o => o.MapFrom(s => s.Id))
           .ForMember(d => d.OriginalFee,
            o => o.MapFrom(s => s.Invoice != null ? s.Invoice.OriginalAmount : 0))
           .ForMember(d => d.DiscountAmount,
            o => o.MapFrom(s => s.Invoice != null ? s.Invoice.Discount : 0))
            .ForMember(d => d.FinalFee,
            o => o.MapFrom(s => s.Invoice != null ? s.Invoice.FinalAmount : 0));
            CreateMap<Invoice, InvoiceDto>();


        }
    }
}
