using HRSystem.DTO.BranchDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Success
{
    public class BranchByIdSuccessExample : IExamplesProvider<BranchDTO>
    {
        public BranchDTO GetExamples()
        {
            return new BranchDTO
            {
                Id = 10,
                Name = "Main Headquarters",
                Latitude = 30.0444,
                Longitude = 31.2357,
                Radius = 200.0
            };
        }
    }
}
