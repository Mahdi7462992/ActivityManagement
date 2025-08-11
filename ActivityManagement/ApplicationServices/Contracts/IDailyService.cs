using ActivityManagement.ApplicationServices.Dtos.DailyDtos;
using ActivityManagement.Frameworks.ResponseFrameworks.Contracts;

namespace ActivityManagement.ApplicationServices.Contracts
{
    public interface IDailyService
    {
        Task<IResponse<DeleteDailyServiceDto>> Delete(Guid id);
        Task<IResponse<GetDailyServiceDto>> Get(GetDailyServiceDto dto);
        Task<IResponse<GetAllDailyServiceDto>> GetAll();
        Task<IResponse<PostDailyServiceDto>> Post(PostDailyServiceDto dto);
        Task<IResponse<PutDailyServiceDto>> Put(PutDailyServiceDto dto);
    }
}
