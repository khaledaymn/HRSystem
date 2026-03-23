using HRSystem.DTO.BranchDTOs;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Swagger.BranchsExamples.Responses.Success
{
    public class BranchSuccessExample : IExamplesProvider<List<BranchDTO>>
    {
        public List<BranchDTO> GetExamples()
        {
            return new List<BranchDTO>
        {
            new BranchDTO { Id = 1, Name = "Cairo Office", Latitude = 30.0444, Longitude = 31.2357, Radius = 100.0 },
            new BranchDTO { Id = 2, Name = "Alexandria Hub", Latitude = 31.2001, Longitude = 29.9187, Radius = 150.0 }
        };
        }
    }
}
