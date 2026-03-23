using HRSystem.DTO.BranchDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Success
{
    public class CreateBranchSuccessExample : IExamplesProvider<BranchDTO>
    {
        public BranchDTO GetExamples()
        {
            return new BranchDTO
            {
                Id = 3,
                Name = "New Cairo Branch",
                Latitude = 30.0131,
                Longitude = 31.4514,
                Radius = 100.0
            };
        }
    }
}
