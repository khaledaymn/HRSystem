using HRSystem.DTO.BranchDTOs;
using HRSystem.Helper;
using HRSystem.Services.BranchServices;
using HRSystem.Swagger.BranchsExamples.Requests;
using HRSystem.Swagger.BranchsExamples.Responses.Error;
using HRSystem.Swagger.BranchsExamples.Responses.Success;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;

namespace HRSystem.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BranchsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BranchsController> _logger;
        public BranchsController(ILogger<BranchsController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        #region Get All Branches
        [HttpGet]
        [Route("~/Branchs/GetAll")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAllBranches",
            Summary = "Retrieve a comprehensive list of all company branches",
            Description = "### 🌍 Global Location Directory\n\n" +
                          "Fetches all registered branches with their complete spatial configuration. This data is critical for assigning employees to locations and validating GPS check-ins.\n\n" +
                          "#### **⚙️ Operational Insights:**\n" +
                          "| Attribute | Business Logic |\n" +
                          "| :--- | :--- |\n" +
                          "| **Spatial Data** | Provides `Latitude` and `Longitude` for map rendering. |\n" +
                          "| **Radius Guard** | Defines the physical boundary (in meters) for valid attendance via the mobile app. |\n" +
                          "| **Access Control** | Strictly limited to **Admin** role for organizational oversight. |\n\n" +
                          "#### **🚨 Error Handling:**\n" +
                          "* **500 Internal Error**: Returned if the database fails or the service layer returns a null reference.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(BranchSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(BranchErrorExample))]
        [ProducesResponseType(typeof(List<BranchDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllBranches()
        {
            _logger.LogInformation("Received request to retrieve all branches.");

            try
            {
                var branches = await _unitOfWork.BranchServices.GetAllBranchesAsync();

                if (branches == null)
                {
                    _logger.LogWarning("Branch service returned null.");
                    return StatusCode(StatusCodes.Status500InternalServerError, "Unexpected error occurred while retrieving branches.");
                }

                _logger.LogInformation("Successfully retrieved {BranchCount} branches.", branches.Count);
                return Ok(branches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve branches. Error: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while retrieving branches.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Get Branch By Id
        [HttpGet]
        [Route("~/Branchs/GetById")]
        [Authorize(Roles = Roles.Admin + ", " + Roles.User)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetBranchProfile",
            Summary = "Retrieve a specific branch profile by ID",
            Description = "### 📍 Precision Location Discovery\n\n" +
                        "Fetches a single branch's metadata and geospatial configuration. This profile is essential for mobile clients to initialize regional **Geo-fencing** parameters.\n\n" +
                        "#### **⚙️ Data Mapping Intelligence:**\n" +
                        "| Feature | Technical Application |\n" +
                        "| :--- | :--- |\n" +
                        "| **Spatial Coordinates** | Returns `Latitude` and `Longitude` for precise GPS anchoring. |\n" +
                        "| **Boundary Definition** | Returns the `Radius` (in meters) which defines the valid attendance perimeter. |\n" +
                        "| **ID Validation** | Enforces a positive integer constraint at the service layer to prevent invalid queries. |\n\n" +
                        "#### **🔐 Security Context:**\n" +
                        "* **Authorized Access**: Open to both `Admin` and `User` roles to allow employees to see their assigned branch details.\n" +
                        "* **Error Handling**: Returns a 404 status if the requested ID does not correspond to an active branch record.",
            Tags = new[] { "2. Personnel & Organization" } // تم الربط بالتاج الصحيح بناءً على طلبك
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(BranchByIdSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(BranchNotFoundErrorExample))]
        [ProducesResponseType(typeof(BranchDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBranchById(int id)
        {

            try
            {
                var branch = await _unitOfWork.BranchServices.GetBranchByIdAsync(id);

                if (branch == null)
                {
                    _logger.LogWarning("Branch with ID {BranchId} not found.", id);
                    return NotFound(new { Message = $"Branch with ID {id} not found." });
                }

                _logger.LogInformation("Successfully retrieved branch with ID: {BranchId}", id);
                return Ok(branch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve branch with ID: {BranchId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while retrieving the branch.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Create Branch
        [HttpPost]
        [Route("~/Branchs/CreateBranch")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostBranch",
            Summary = "Initialize a new physical branch location",
            Description = "### 🏗️ Infrastructure Provisioning\n\n" +
                        "Registers a new corporate branch into the HRSystem. This operation defines the geographic 'Safe Zone' where employees are permitted to record attendance.\n\n" +
                        "#### **⚙️ Provisioning Logic:**\n" +
                        "| Stage | Action | Purpose |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Validation** | Model State Check | Ensures `Latitude`/`Longitude` fall within global GPS bounds and name is unique. |\n" +
                        "| **2. Persistence** | DB Insertion | Commits the spatial configuration to the `Branches` table. |\n" +
                        "| **3. Response** | Resource Mapping | Returns a `201 Created` status with the newly assigned Database ID. |\n\n" +
                        "#### **⚠️ Geo-fencing Requirements:**\n" +
                        "* **Radius Precision**: The `Radius` must be sufficient to account for GPS drift (recommended: 50m - 200m).\n" +
                        "* **Authorization**: Strictly limited to **Admin** role for organizational infrastructure management.",
            Tags = new[] { "2. Personnel & Organization" } // تم الربط بالتاج الصحيح بناءً على DocumentFilter
        )]
        [SwaggerRequestExample(typeof(AddBranchDTO), typeof(CreateBranchRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status201Created, typeof(CreateBranchSuccessExample))]
        [ProducesResponseType(typeof(BranchDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateBranch([FromBody] AddBranchDTO branchDto)
        {
            try
            {
                var createdBranch = await _unitOfWork.BranchServices.CreateAsync(branchDto);

                if (createdBranch == null)
                {
                    _logger.LogError("Branch creation returned null unexpectedly.");
                    return StatusCode(StatusCodes.Status500InternalServerError, new { Message = "Failed to create branch due to an unexpected error." });
                }

                _logger.LogInformation("Successfully created branch with ID: {BranchId}", createdBranch.Id);
                return CreatedAtAction(nameof(GetBranchById), new { id = createdBranch.Id }, createdBranch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create branch with name: {BranchName}. Error: {Message}", branchDto.Name, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while creating the branch.",
                    Error = ex.Message 
                });
            }
        }

        #endregion

        #region Update Branch

        [HttpPut]
        [Route("~/Branchs/UpdateBranch")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutBranch",
            Summary = "Update existing branch configuration",
            Description = "### 🔄 Spatial Data Synchronization\n\n" +
                        "Modifies an existing branch's administrative name or geographic Geo-fencing parameters. This endpoint is critical for adjusting operational boundaries as office locations evolve.\n\n" +
                        "#### **⚙️ Update Logic (Delta Mapping):**\n" +
                        "| Field Status | Service Action |\n" +
                        "| :--- | :--- |\n" +
                        "| **Provided Value** | Overwrites the existing value in the database. |\n" +
                        "| **Null / Empty** | Ignored; the original database value is preserved. |\n\n" +
                        "#### **⚠️ Operational Guards:**\n" +
                        "* **Existence Check**: Returns a 404 if the provided `Id` does not match any active record.\n" +
                        "* **ID Validation**: Strictly requires a positive integer `Id` > 0.\n" +
                        "* **Consistency**: Updating spatial coordinates (`Latitude`/`Longitude`) will immediately affect all employees assigned to this branch for attendance validation.",
            Tags = new[] { "2. Personnel & Organization" } 
        )]
        [SwaggerRequestExample(typeof(BranchDTO), typeof(UpdateBranchRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateBranchSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(UpdateBranchNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(UpdateBranchServerErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateBranch([FromBody] BranchDTO branchDto)
        {
            try
            {
                var updatedBranch = await _unitOfWork.BranchServices.UpdateAsync(branchDto);

                if (updatedBranch == null)
                {
                    _logger.LogWarning("Branch with ID {BranchId} not found.", branchDto.Id);
                    return NotFound(new { Message = $"Branch with ID {branchDto.Id} not found." });
                }

                _logger.LogInformation("Successfully updated branch with ID: {BranchId}", branchDto.Id);
                return Ok(new { Message = "Successfully updated branch", updatedBranch });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update branch with ID: {BranchId}. Error: {Message}", branchDto.Id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while updating the branch.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Delete Branch

        [HttpDelete]
        [Route("~/Branchs/DeleteBranch/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "TerminateBranch",
            Summary = "Permanently remove a branch location",
            Description = "### ⚠️ Infrastructure Decommissioning\n\n" +
                        "Permanently deletes a physical branch from the organizational structure. This action is irreversible and should be performed with caution.\n\n" +
                        "#### **⚙️ Operational Workflow:**\n" +
                        "| Stage | Action | Purpose |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Validation** | Positive ID Check | Ensures the ID is greater than zero before hitting the database. |\n" +
                        "| **2. Existence Check** | Soft Inquiry | Verifies the record exists in the `Branches` table. |\n" +
                        "| **3. Execution** | Hard Delete | Removes the record and commits the change via Unit of Work. |\n\n" +
                        "#### **🚨 Critical Impact:**\n" +
                        "* **Data Integrity**: Deleting a branch that still has assigned employees may cause foreign key constraint violations if not handled by the database schema.\n" +
                        "* **Authorization**: Restricted to **Admin** role only.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DeleteBranchSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(DeleteBranchNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(DeleteBranchServerErrorExample))]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            try
            {
                var result = await _unitOfWork.BranchServices.DeleteAsync(id);

                if (!result)
                {
                    _logger.LogWarning("Branch with ID {BranchId} not found.", id);
                    return NotFound(new { Message = $"Branch with ID {id} not found." });
                }

                _logger.LogInformation("Successfully deleted branch with ID: {BranchId}", id);
                return Ok("Successfully deleted branch"); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete branch with ID: {BranchId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Message = "An error occurred while deleting the branch.",
                    Error = ex.Message
                });
            }
        }

        #endregion
    }
}
