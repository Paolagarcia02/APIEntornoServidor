using WorkshopAPI.DTOs;
using WorkshopAPI.Models;

namespace WorkshopAPI.Services
{
    public interface IMechanicService
    {
        Task<List<Mechanic>> GetMechanicsAsync(string firstName, string lastName);
        Task<Mechanic> GetOneMechanicAsync(int id);
        
        Task<bool> AddMechanicAsync(AddMechanicDTO dto);
        Task<bool> UpdateMechanicAsync(UpdateMechanicDTO dto);
        Task<bool> DeleteMechanicAsync(int id);
    }
}