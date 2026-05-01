using AutoMapper;
using Clinic.Domain.DTOs.Patients;
using Clinic.Domain.Entites;
using Clinic.Domain.Repositories;
using Clinic.Domain.Specifications.Clinic.Specifications;
using Clinic.Domain.Specifications.Clinic.Specifications.Patients;
using Service_Abstraction;
using Service_Abstraction.Generic_Pagination;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Service
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PatientService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<int> CreateAsync(PatientDto dto)
        {
            var patient = _mapper.Map<Patient>(dto);

            await _unitOfWork.Reposit<Patient>().AddAsync(patient);
            await _unitOfWork.CompleteAsync();

            return patient.Id;
        }

        public async Task UpdateAsync(int id, PatientDto dto)
        {
            var repo = _unitOfWork.Reposit<Patient>();
            var patient = await repo.GetByIdAsync(id);

            if (patient == null)
                throw new KeyNotFoundException("Patient not found");

            _mapper.Map(dto, patient);
            repo.Update(patient);

            await _unitOfWork.CompleteAsync();
        }



        // Need to check if the patient has related appointments or medical records before deletion
        //Done
        public async Task DeleteAsync(int id)
        {
            var repo = _unitOfWork.Reposit<Patient>();
            var patient = await repo.GetEntityWithSpec(new PatientWithMedicalHistorySpecification(id));

            if (patient == null)
                throw new KeyNotFoundException("Patient not found");

            repo.Delete(patient);
            await _unitOfWork.CompleteAsync();
        }




        public async Task<PatientSearchDto?> GetByPhoneAsync(string phone)
        {
            var spec = new PatientByPhoneSpecification(phone);

            var patient = await _unitOfWork
                .Reposit<Patient>()
                .GetEntityWithSpec(spec);

            if (patient == null)
                return null;

            return _mapper.Map<PatientSearchDto>(patient);
        }


        public async Task<IReadOnlyList<PatientSearchDto>> SearchByNameAsync(string name)
        {
            var spec = new PatientByNameSpecification(name);

            var patients = await _unitOfWork
                .Reposit<Patient>()
                .ListAsync(spec);

            return _mapper.Map<IReadOnlyList<PatientSearchDto>>(patients);
        }   



        public async Task<Pagination<PatientListDto>> GetAllAsync(PatientSpecParams param)
        {
            var spec = new PatientsWithPaginationSpecification(param);
            var countSpec = new PatientCountSpecification();

            var totalCount = await _unitOfWork
                .Reposit<Patient>()
                .GetCountWithSpecAsync(countSpec);

            var patients = await _unitOfWork
               .Reposit<Patient>()
               .ListAsync(spec);

            var data = _mapper.Map<IReadOnlyList<PatientListDto>>(patients);

            return new Pagination<PatientListDto>(
                param.PageSize,
                param.PageIndex,
                data,
                totalCount
            );

        }


        public async Task<PatientListDto?> GetPatientMedicalHistoryByPhoneAsync(string phone)
        {
            var spec = new PatientWithMedicalHistorySpecification(phone);

            var patient = await _unitOfWork.Reposit<Patient>().GetEntityWithSpec(spec);

            if (patient == null) return null;

            return _mapper.Map<PatientListDto>(patient);
        }

        public async Task<IReadOnlyList<PatientListDto>> SearchMedicalHistoryByNameAsync(string name)
        {
            var spec = new PatientWithMedicalHistorySpecification(name, true);

            var patients = await _unitOfWork.Reposit<Patient>().ListAsync(spec);

            return _mapper.Map<IReadOnlyList<PatientListDto>>(patients);
        }



        public async Task<IReadOnlyList<PatientListDto>> GetTodayPatientsForDoctorAsync()
        {
            var spec = new TodayPatientsSpecification();
            var appointments = await _unitOfWork.Reposit<Appointment>().ListAsync(spec);
            var patients = appointments.Select(a => a.Patient).ToList();
            return _mapper.Map<IReadOnlyList<PatientListDto>>(patients);
        }

        public async Task ResetBalanceAsync(int id)
        {
            var repo = _unitOfWork.Reposit<Patient>();
            var patient = await repo.GetByIdAsync(id);

            if (patient == null)
                throw new KeyNotFoundException("Patient not found");

            patient.Balance = 0;

            repo.Update(patient);
            await _unitOfWork.CompleteAsync();
        }
    }
}
