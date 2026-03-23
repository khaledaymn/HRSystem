using HRSystem.DTO.RoleDTOs;
using HRSystem.Extend;
using HRSystem.Helper;
using HRSystem.Services.RolesServices;
using HRSystem.Swagger.RoleExamples.Requests;
using HRSystem.Swagger.RoleExamples.Responses.Error;
using HRSystem.Swagger.RoleExamples.Responses.Success;
using HRSystem.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using Swashbuckle.AspNetCore.Filters;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
namespace HRSystem.Controllers
{
    [Authorize(Roles = Roles.Admin)] 
    [ApiController]
    [Route("[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RoleController> _logger;
        public RoleController(ILogger<RoleController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        #region Create Role

        [HttpPost]
        [Route("~/Roles/Create")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostNewRole",
            Summary = "Register a new security role",
            Description = "### 🔐 Security Privilege Provisioning\n\n" +
                        "Adds a new administrative or functional role to the system's Identity store. This role can later be assigned to employees to control access to specific endpoints.\n\n" +
                        "#### **⚙️ Role Creation Logic:**\n" +
                        "| Phase | Action | Purpose |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Normalization** | Case-Insensitive Check | Identity Core ensures 'Admin' and 'admin' are treated as duplicates. |\n" +
                        "| **2. Validation** | Integrity Check | Verifies the role name is not null and meets system length requirements. |\n" +
                        "| **3. Persistence** | Store Sync | Commits the new role to the `AspNetRoles` table. |\n\n" +
                        "#### **⚠️ Constraints:**\n" +
                        "* **Admin Only**: This operation requires an active administrative session.\n" +
                        "* **Uniqueness**: Role names must be unique system-wide.",
            Tags = new[] { "2. Personnel & Organization" } 
        )]
        [SwaggerRequestExample(typeof(RoleCreateDTO), typeof(CreateRoleRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status201Created, typeof(CreateRoleSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(RoleExistsErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] RoleCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for creating role: {Errors}",
                    string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid data provided.",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }
            try
            {
                var result = await _unitOfWork.RolesServices.CreateAsync(model.RoleName);

                if (result != null)
                {
                    _logger.LogInformation("Role created successfully with ID: {RoleId}", result.Id);
                    return Created(
                        "",
                        new
                        {
                            Success = true,
                            Message = "Role created successfully.",
                            Data = result
                        });
                }

                _logger.LogWarning("Failed to create role with name: {RoleName}", model.RoleName);
                return BadRequest(new { Success = false, Message = "Error creating role. Role may already exist or invalid data provided." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create role with name: {RoleName}. Error: {Message}", model?.RoleName, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while creating the role.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Get All 

        [HttpGet]
        [Route("~/Roles/GetAll")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAllSecurityRoles",
            Summary = "Retrieve a comprehensive list of all system roles",
            Description = "### 📜 Global Role Directory\n\n" +
                        "Fetches all defined security roles from the **ASP.NET Identity** store. This list is primarily used for administrative mapping and privilege assignment.\n\n" +
                        "#### **⚙️ Retrieval Intelligence:**\n" +
                        "| Logic | Description |\n" +
                        "| :--- | :--- |\n" +
                        "| **Data Transformation** | Automatically maps internal `IdentityRole` entities to light-weight `RoleDTO` objects. |\n" +
                        "| **Empty Handling** | If no roles are configured, the system returns an empty array instead of a 404, ensuring frontend stability. |\n" +
                        "| **Security Boundary** | Accessible strictly by users with the **Admin** role to prevent exposure of security hierarchy. |\n\n" +
                        "#### **⚠️ Response Guidance:**\n" +
                        "* **Success (200)**: Look into the `Data` field for the list of roles.\n" +
                        "* **Unauthorized (401)**: Triggered if the JWT token is missing or expired.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetAllRolesSuccessExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRoles()
        {
            try
            {
                var allRoles = await _unitOfWork.RolesServices.GetAllAsync();

                if (allRoles == null || !allRoles.Any())
                {
                    _logger.LogInformation("No roles available.");
                    return Ok(new
                    {
                        Success = true,
                        Message = "No roles found in the system.",
                        Data = Enumerable.Empty<RoleDTO>()
                    });
                }

                _logger.LogInformation("Successfully retrieved {RoleCount} roles.", allRoles.Count());
                return Ok(new
                {
                    Success = true,
                    Message = "Roles retrieved successfully.",
                    Data = allRoles
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve roles. Error: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving roles.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Get By Id 

        [HttpGet]
        [Route("~/Roles/GetById/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetSingleSecurityRole",
            Summary = "Retrieve a specific security role profile",
            Description = "### 🔍 Target Privilege Discovery\n\n" +
                        "Fetches the full metadata of a security role identified by its unique GUID. This endpoint is vital for ensuring consistency before modifying security policies.\n\n" +
                        "#### **⚙️ Retrieval Intelligence:**\n" +
                        "| Factor | Technical Logic |\n" +
                        "| :--- | :--- |\n" +
                        "| **ID Validation** | The service layer enforces a strict non-empty string check to prevent malformed queries. |\n" +
                        "| **Identity Store Sync** | Directly queries the `AspNetRoles` table using the built-in `FindByIdAsync` manager. |\n" +
                        "| **Consistency Guard** | Returns a clear 404 response if the ID is formatted correctly but does not exist in the store. |\n\n" +
                        "#### **🔐 Security Context:**\n" +
                        "* **Authorization**: Strictly limited to **Admin** role to prevent leakage of the internal security structure.\n" +
                        "* **Input**: Expects a string-based ID (typically a GUID) in the URL path.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetRoleByIdSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(RoleByIdNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRoleById(string id)
        {
            try
            {
                var role = await _unitOfWork.RolesServices.GetByIdAsync(id);

                if (role == null)
                {
                    _logger.LogWarning("Role with ID {RoleId} not found.", id);
                    return NotFound(new { Success = false, Message = $"No role found with ID {id}." });
                }

                _logger.LogInformation("Successfully retrieved role with ID: {RoleId}", id);
                return Ok(new
                {
                    Success = true,
                    Message = "Role retrieved successfully.",
                    Data = role
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve role with ID: {RoleId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving the role.",
                    Error = ex.Message 
                });
            }
        }

        #endregion

        #region Update

        [HttpPut]
        [Route("~/Roles/Update")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutSecurityRole",
            Summary = "Modify an existing security role's name",
            Description = "### 🔄 Role Metadata Synchronization\n\n" +
                        "Updates the descriptive name of a security role in the `AspNetRoles` store. This operation is non-destructive to user assignments as it preserves the original Role GUID.\n\n" +
                        "#### **⚙️ Update Intelligence:**\n" +
                        "| Logic | Description |\n" +
                        "| :--- | :--- |\n" +
                        "| **GUID Consistency** | Ensures that only the name is changed, maintaining all existing employee-to-role relationships. |\n" +
                        "| **Normalization** | The Identity Manager automatically handles name normalization to ensure system-wide consistency. |\n" +
                        "| **Validation Guard** | Rejects requests with null or empty IDs/Names before reaching the database layer. |\n\n" +
                        "#### **⚠️ Critical Impact:**\n" +
                        "* **Naming Conflicts**: The operation will fail if the new `RoleName` matches another existing role.\n" +
                        "* **Permissions**: Strictly restricted to the **Admin** role.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(RoleUpdateDTO), typeof(UpdateRoleRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateRoleSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(UpdateRoleNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] RoleUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for updating role: {Errors}",
                    string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid data provided.",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _unitOfWork.RolesServices.EditAsync(new RoleDTO
                {
                    Id = model.RoleId,
                    Name = model.RoleName
                });

                if (result)
                {
                    _logger.LogInformation("Role with ID {RoleId} updated successfully.", model.RoleId);
                    return Ok(new
                    {
                        Success = true,
                        Message = "Role updated successfully.",
                        Data = new RoleDTO { Id = model.RoleId, Name = model.RoleName }
                    });
                }

                _logger.LogWarning("Failed to update role with ID: {RoleId}", model.RoleId);
                return NotFound(new { Success = false, Message = $"No role found with ID {model.RoleId} or error updating role." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update role with ID: {RoleId}. Error: {Message}", model?.RoleId, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the role.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Detete Role

        [HttpDelete]
        [Route("~/Roles/Delete/{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "TerminateSecurityRole",
            Summary = "Permanently remove a security role",
            Description = "### ⚠️ Irreversible Privilege Removal\n\n" +
                        "Deletes a specific security role from the `AspNetRoles` store. This action is irreversible and should be performed only when the role is no longer assigned to any users.\n\n" +
                        "#### **⚙️ Operational Workflow:**\n" +
                        "| Stage | Action | Purpose |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Identity Check** | `FindByIdAsync` | Verifies the role exists before attempting deletion. |\n" +
                        "| **2. Dependency Check** | System Integrity | Identity Core internally validates if the role can be safely removed. |\n" +
                        "| **3. Finalization** | Hard Delete | Removes the record from the database and clears the security cache. |\n\n" +
                        "#### **🚨 Critical Impact:**\n" +
                        "* **User Assignment**: If the role is currently assigned to users, the deletion may fail depending on the database's foreign key constraints.\n" +
                        "* **Access Loss**: Users currently relying on this role for access will lose those permissions immediately upon deletion.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DeleteRoleSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(DeleteRoleNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(DeleteRoleServerErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var result = await _unitOfWork.RolesServices.DeleteAsync(id);

                if (result)
                {
                    _logger.LogInformation("Role with ID {RoleId} deleted successfully.", id);
                    return Ok(new { Success = true, Message = "Role deleted successfully." });
                }

                _logger.LogWarning("Failed to delete role with ID: {RoleId}", id);
                return NotFound(new { Success = false, Message = $"No role found with ID {id} or error deleting role." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete role with ID: {RoleId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while deleting the role.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Assign User To Role

        [HttpPost]
        [Route("~/Users/AddUserToRole")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "SyncUserRoles",
            Summary = "Synchronize employee security roles",
            Description = "### 🔐 Security Role Synchronization\n\n" +
                          "This endpoint performs an **Atomic Override** of an employee's security privileges. It clears all existing roles and assigns a new specified set.\n\n" +
                          "#### **⚙️ Synchronization Logic:**\n" +
                          "| Step | Action | Description |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **1. Identity Check** | User & Role Validation | Ensures the `UserId` exists and all `RoleNames` are defined in the system. |\n" +
                          "| **2. Clean Slate** | Role Purge | Executes `RemoveFromRolesAsync` to wipe any previous assignments. |\n" +
                          "| **3. Re-assignment** | Role Injection | Executes `AddToRolesAsync` to apply the new security context. |\n\n" +
                          "#### **⚠️ Critical Rules:**\n" +
                          "* **Partial Failure**: If role removal fails, the new roles will not be added to maintain consistency.\n" +
                          "* **JWT Refresh**: The affected user may need to re-login to reflect role changes in their JWT claims.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(UpdateUserRolesDTO), typeof(AssignRoleRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AssignRoleSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(RoleNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateUserRoles(UpdateUserRolesDTO dto)
        {
            try
            {
                var (success, message, errors) = await _unitOfWork.RolesServices.UpdateUserRolesAsync(dto.UserId, dto.RoleName);

                if (!success)
                {
                    _logger.LogWarning("Failed to add user with ID: {UserId} to role: {RoleName}. Message: {Message}", dto.UserId, dto.RoleName, message);
                    return BadRequest(new { Success = false, Message = message, Errors = errors?.Select(e => e.Description) });
                }

                _logger.LogInformation("User with ID: {UserId} added to role: {RoleName} successfully.", dto.UserId, dto.RoleName);
                return Ok(new { Success = true, Message = message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add user with ID: {UserId} to role: {RoleName}. Error: {Message}", dto.UserId, dto.RoleName, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while adding the user to the role.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Delete User From Role

        [HttpDelete]
        [Route("users/{userId}/roles/{roleName}")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "RevokeUserRole",
            Summary = "Revoke a specific security role from an employee",
            Description = "### 🛡️ Granular Privilege Revocation\n\n" +
                        "Removes a single specified role from an employee's profile while preserving their other existing permissions. This is a critical operation for internal role transitions.\n\n" +
                        "#### **⚙️ Revocation Workflow:**\n" +
                        "| Phase | Action | Purpose |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Identity Check** | `FindByIdAsync` | Confirms the target employee exists in the system. |\n" +
                        "| **2. Role Verification** | `RoleExistsAsync` | Confirms the specified role name is valid and active. |\n" +
                        "| **3. Membership Audit** | `IsInRoleAsync` | Prevents redundant operations if the user doesn't possess the role. |\n" +
                        "| **4. Execution** | `RemoveFromRoleAsync` | Safely detaches the role from the user in the `AspNetUserRoles` table. |\n\n" +
                        "#### **⚠️ Security Notes:**\n" +
                        "* **Real-time Impact**: The change is effective immediately in the database, but active sessions may require a token refresh.\n" +
                        "* **Admin Privileges**: Only users with elevated `Admin` roles can perform revocation.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DeleteUserFromRoleSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(UserNotInRoleErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUserFromRole(string userId, string roleName)
        {
            try
            {
                var (success, message, errors) = await _unitOfWork.RolesServices.DeleteUserFromRoleAsync(userId, roleName);

                if (!success)
                {
                    _logger.LogWarning("Failed to remove user with ID: {UserId} from role: {RoleName}. Message: {Message}", userId, roleName, message);
                    return BadRequest(new { Success = false, Message = message, Errors = errors?.Select(e => e.Description) });
                }

                _logger.LogInformation("User with ID: {UserId} removed from role: {RoleName} successfully.", userId, roleName);
                return Ok(new { Success = true, Message = message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to remove user with ID: {UserId} from role: {RoleName}. Error: {Message}", userId, roleName, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while removing the user from the role.",
                    Error = ex.Message
                });
            }
        }
        #endregion

    }
}
