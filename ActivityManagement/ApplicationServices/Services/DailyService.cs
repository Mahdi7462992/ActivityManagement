using System.Net;
using System;
using ActivityManagement.ApplicationServices.Contracts;
using ActivityManagement.ApplicationServices.Dtos.DailyDtos;
using ActivityManagement.Frameworks.ResponseFrameworks;
using ActivityManagement.Frameworks;
using ActivityManagement.Frameworks.ResponseFrameworks.Contracts;
using ActivityManagement.Models.Services.Contracts;
using ActivityManagement.Models.DomainModels;

namespace ActivityManagement.ApplicationServices.Services
{
    public class DailyService : IDailyService
    {
        private readonly IDailyRepository _dailyRepository;
        public DailyService(IDailyRepository dailyRepository)
        {
            _dailyRepository = dailyRepository;
        }

        public async Task<IResponse<DeleteDailyServiceDto>> Delete(Guid id)
        {
            if (id == Guid.Empty)
            {
                return new Response<DeleteDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }

            var daily = new Daily()
            {
                Id = id,
            };
            var deleteResponse = await _dailyRepository.DeleteAsync(daily);
            if (deleteResponse == null || !deleteResponse.IsSuccessful)
            {
                return new Response<DeleteDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }

            var responseDto = new DeleteDailyServiceDto()
            {
                Id = id,
            };

            var response = new Response<DeleteDailyServiceDto>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, responseDto);
            return response;
        }

        public async Task<IResponse<GetDailyServiceDto>> Get(GetDailyServiceDto dto)
        {
            var daily = new Daily()
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                DueDate = dto.DueDate,
            };
            var selectResponse = await _dailyRepository.Select(daily);

            if (selectResponse is null)
            {
                return new Response<GetDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }

            if (!selectResponse.IsSuccessful)
            {
                return new Response<GetDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.Error, null);
            }
            var getPersonServiceDto = new GetDailyServiceDto()
            {
                Id = selectResponse.Value.Id,
                Title = selectResponse.Value.Title,
                Description = selectResponse.Value.Description,
                IsCompleted = selectResponse.Value.IsCompleted,
                DueDate = selectResponse.Value.DueDate,
            };
            var response = new Response<GetDailyServiceDto>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, getPersonServiceDto);
            return response;
        }

        public async Task<IResponse<GetAllDailyServiceDto>> GetAll()
        {
            var selectAllResponse = await _dailyRepository.SelectAll();

            if (selectAllResponse is null)
            {
                return new Response<GetAllDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }

            if (!selectAllResponse.IsSuccessful)
            {
                return new Response<GetAllDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.Error, null);
            }

            var getAllDailyDto = new GetAllDailyServiceDto() { GetDailyServiceDtos = new List<GetDailyServiceDto>() };

            foreach (var item in selectAllResponse.Value)
            {
                var dailyDto = new GetDailyServiceDto()
                {
                    Id = item.Id,
                    Title = item.Title,
                    Description = item.Description,
                    IsCompleted = item.IsCompleted,
                    DueDate = item.DueDate
                };
                getAllDailyDto.GetDailyServiceDtos.Add(dailyDto);
            }

            var response = new Response<GetAllDailyServiceDto>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, getAllDailyDto);
            return response;
        }

        public async Task<IResponse<PostDailyServiceDto>> Post(PostDailyServiceDto dto)
        {
            if (dto is null)
            {
                return new Response<PostDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }
            var postedDaily = new Daily()
            {
                Id = new Guid(),
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
                DueDate = dto.DueDate,
            };
            var insertedResponse = await _dailyRepository.InsertAsync(postedDaily);

            if (!insertedResponse.IsSuccessful)
            {
                return new Response<PostDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.Error, dto);
            }

            var response = new Response<PostDailyServiceDto>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, dto);
            return response;
        }

        public async Task<IResponse<PutDailyServiceDto>> Put(PutDailyServiceDto dto)
        {
            if (dto is null)
            {
                return new Response<PutDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }
            var putPerson = new Daily()
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted,
            };
            var updateResponse = await _dailyRepository.UpdateAsync(putPerson);
            if (!updateResponse.IsSuccessful)
            {
                return new Response<PutDailyServiceDto>(false, HttpStatusCode.UnprocessableContent, ResponseMessages.NullInput, null);
            }
            var response = new Response<PutDailyServiceDto>(true, HttpStatusCode.OK, ResponseMessages.SuccessfullOperation, dto);
            return response;
        }
    }
}
