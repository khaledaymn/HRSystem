using HRSystem.DTO.BranchDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Requests
{
    public class CreateBranchRequestExample : IExamplesProvider<AddBranchDTO>
    {
        public AddBranchDTO GetExamples()
        {
            return new AddBranchDTO
            {
                Name = "New Cairo Branch",
                Latitude = 30.0131,
                Longitude = 31.4514,
                Radius = 100.0
            };
        }
    }
}
