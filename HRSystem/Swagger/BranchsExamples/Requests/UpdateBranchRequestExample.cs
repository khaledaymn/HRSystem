using HRSystem.DTO.BranchDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Requests
{
    public class UpdateBranchRequestExample : IExamplesProvider<BranchDTO>
    {
        public BranchDTO GetExamples()
        {
            return new BranchDTO
            {
                Id = 1,
                Name = "Main Branch - New Building",
                Radius = 300.0 
            };
        }
    }
}
