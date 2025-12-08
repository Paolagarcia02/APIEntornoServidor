using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{

    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<List<Client>> GetClientsAsync()
        {
            List<Client> clients = await _clientRepository.GetClientsAsync();
            if (IdClient > 0)
            {
                clients = clients.FindAll(client => client.Id == IdClient);
            }
            if (!string.IsNullOrEmpty(DNI))
            {
                clients = clients.FindAll(client => client.DNI.Contains(DNI));
            }
            return clients;
        }

        public async Task<Client> GetOneClientAsync( int id)
        {
            Client client = await _clientRepository.GetOneClientAsync(id);
            return client;
        }

        public async Task<bool> AddClientAsync(Client client)
        {
            bool bRet = await _clientRepository.AddClientAsync(client);
            return bRet;
        }

        public async Task<bool> UpdateCLientAsync(Client client)
        {
            bool bRet = await _clientRepository.UpdateClientAsync(client);
            return bRet;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            bool bRet = await _clientRepository.DeleteClientAsync(id);
            return bRet;
        }


    }
}