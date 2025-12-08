using Models;

namespace WorkshopAPI.Services
{

    public interface IMechanicServices
    {
        Task<List<Mechanic>> GetMechanicsAsync(int idMechanic, string FirstName);
        public Task<Mechanic> GetOneMechanicAsync(int id);
        Task<bool> AddMechanicAsync(Mechanic mechanic);
        Task<bool> UpdateMechanicAsync(Mechanic mechanic);
        Task<bool> DeleteAsync(int id);
    }
}