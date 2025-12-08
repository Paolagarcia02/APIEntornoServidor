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

        public async Task<List<Mechanic>> GetMechanicsAsync()
        {
            List<Mechanic> mechanics = await _mechanicRepository.GetMechanicAsync();
            if (IdMechanic > 0)
            {
                mechanics = mechanics.FindAll(mechanic => mechanic.Id == IdMechanic);
            }
            if (!string.IsNullOrEmpty(FirstName))
            {
                mechanics = mechanics.FindAll(mechanic => mechanic.FirstName.Contains(FirstName));
            }
            return mechanics;
        }

        public async Task<Mechanic> GetOneMechanicAsync(int id)
        {
            Mechanic mechanic = await _mechanicRepository.GetOneMechanicAsync(id);
            return mechanic;
        }
        public async Task<bool> AddMechanicAsync(Mechanic mechanic)
        {
            bool bRet = await _mechanicRepository.AddMechanicAsync(mechanic);
            return bRet;
        }

        public async Task<bool> UpdateMechanicAsync(Mechanic mechanic)
        {
            bool bRet = await _mechanicRepository.UpdateMechanicAsync(mechanic);
            return bRet;
        }

        public async Task<bool> DeleteMechanicAsync(int id)
        {
            bool bRet = await _mechanicRepository.DeleteMechanicAsync(id);
            return bRet;
        }
    }
}