using WorkshopAPI.DTOs;
using WorkshopAPI.Models;
using WorkshopAPI.Repositories;

namespace WorkshopAPI.Services
{
    public class OpinionService : IOpinionService
    {
        private readonly IOpinionRepository _opinionRepository;

        public OpinionService(IOpinionRepository opinionRepository)
        {
            _opinionRepository = opinionRepository;
        }

        public async Task<List<Opinion>> GetOpinionsAsync(DateTime dateDescription, int rating)
        {
            List<GetOpinionDTO> dtos = await _opinionRepository.GetOpinionsAsync();
            List<Opinion> opinions = new List<Opinion>();

            foreach (var dto in dtos)
            {
                opinions.Add(new Opinion
                {
                    Id = dto.Id,
                    NameUser = dto.NameUser,
                    DescriptionText = dto.DescriptionText,
                    DateDescription = dto.DateDescription,
                    Rating = dto.Rating
                });
            }

            if (dateDescription != default)
            {
                opinions = opinions.FindAll(o => o.DateDescription == dateDescription);
            }
            if (rating != 0)
            {
                opinions = opinions.FindAll(o => o.Rating == rating);
            }
            return opinions;
        }

        public async Task<Opinion> GetOneOpinionAsync(int rating)
        {
            GetOpinionDTO dto = await _opinionRepository.GetOneOpinionAsync(rating);
            if (dto == null) return null;

            return new Opinion
            {
                Id = dto.Id,
                NameUser = dto.NameUser,
                DescriptionText = dto.DescriptionText,
                DateDescription = dto.DateDescription,
                Rating = dto.Rating
            };
        }

        public async Task<bool> AddOpinionAsync(AddOpinionDTO dto)
        {
            return await _opinionRepository.AddOpinionAsync(dto);
        }

        public async Task<bool> UpdateOpinionAsync(UpdateOpinionDTO dto)
        {
            return await _opinionRepository.UpdateOpinionAsync(dto);
        }

        public async Task<bool> DeleteOpinionAsync(int id)
        {
            return await _opinionRepository.DeleteOpinionAsync(id);
        }

    }
}