using HRSystem.DTO.BranchDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Success
{
    public class UpdateBranchSuccessExample : IExamplesProvider<object>
    {
        public object GetExamples() => new
        {
            message = "Successfully updated branch",
            updatedBranch = new BranchDTO
            {
                Id = 1,
                Name = "Main Branch - New Building",
                Latitude = 30.0444,
                Longitude = 31.2357,
                Radius = 300.0
            }
        };
    }
}
