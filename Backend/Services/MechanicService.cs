using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{
    public class MechanicService : IMechanicService
    {
        private readonly IMechanicRepository _mechanicRepository;

        public MechanicService(IMechanicRepository mechanicRepository)
        {
            _mechanicRepository = mechanicRepository;
        }

        public async Task<List<Mechanic>> GetMechanicsAsync(string firstName, string lastName)
        {
            // 1. Obtener DTOs
            List<GetMechanicDTO> dtos = await _mechanicRepository.GetMechanicsAsync();
            
            // 2. Mapear a Modelos
            List<Mechanic> mechanics = new List<Mechanic>();
            foreach (var dto in dtos)
            {
                mechanics.Add(new Mechanic
                {
                    Id = dto.Id,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Specialty = dto.Specialty,
                    Salary = dto.Salary,
                    HiringDate = dto.HiringDate
                });
            }

            // 3. Filtros en memoria
            if (!string.IsNullOrEmpty(firstName))
            {
                mechanics = mechanics.FindAll(m => m.FirstName.Contains(firstName));
            }
            if (!string.IsNullOrEmpty(lastName))
            {
                mechanics = mechanics.FindAll(m => m.LastName.Contains(lastName));
            }
            return mechanics;
        }

        public async Task<Mechanic> GetOneMechanicAsync(int id)
        {
            GetMechanicDTO dto = await _mechanicRepository.GetOneMechanicAsync(id);
            if (dto == null) return null;

            return new Mechanic
            {
                Id = dto.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Specialty = dto.Specialty,
                Salary = dto.Salary,
                HiringDate = dto.HiringDate
            };
        }

        public async Task<bool> AddMechanicAsync(AddMechanicDTO dto)
        {
            return await _mechanicRepository.AddMechanicAsync(dto);
        }

        public async Task<bool> UpdateMechanicAsync(UpdateMechanicDTO dto)
        {
            return await _mechanicRepository.UpdateMechanicAsync(dto);
        }

        public async Task<bool> DeleteMechanicAsync(int id)
        {
            return await _mechanicRepository.DeleteMechanicAsync(id);
        }
    }
}