using WorkshopAPI.DTOs;

namespace WorkshopAPI.Repositories
{
    public interface IMechanicRepository
    {
        Task<List<GetMechanicDTO>> GetMechanicsAsync();
        Task<GetMechanicDTO> GetOneMechanicAsync(int id);
        Task<bool> AddMechanicAsync(AddMechanicDTO dto);
        Task<bool> UpdateMechanicAsync(UpdateMechanicDTO dto);
        Task<bool> DeleteMechanicAsync(int id);
    }
}