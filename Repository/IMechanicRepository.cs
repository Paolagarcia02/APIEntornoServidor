using WorkshopAPI.models;

namespace WorkshopAPI.Repositories
{
    public interface IMechanicRepository
    {
        public Task<List<Mechanic>> GetMechanicsAsync();

        public Task<Mechanic> GetOneMechanicAsync(int id);
        public Task<bool> AddMechanicAsync(Mechanic mechanic);
        public Task<bool> UpdateMechanicAsync(Mechanic mechanic);
        public Task<bool> DeleteMechanicAsync(int Id);
    }
}