using HRSystem.DTO.AttendanceDTOs;
using HRSystem.DTO.AuthenticationDTOs;
using HRSystem.DTO.EmployeeDTOs;
using HRSystem.DTO.UserDTOs;
using HRSystem.Helper;
using HRSystem.Models;
using HRSystem.Services.UsersServices;
using HRSystem.Services.VacationServices;
using HRSystem.Swagger.UsersExamples.Requests;
using HRSystem.Swagger.UsersExamples.Responses.Error;
using HRSystem.Swagger.UsersExamples.Responses.Success;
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
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UsersController> _logger;

        public UsersController(ILogger<UsersController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        #region Create User

        [HttpPost]
        [Route("~/Users/Create")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PostUser",
            Summary = "Register and onboard a new employee",
            Description = "### 🚀 Automated Employee Onboarding\n\n" +
                        "This endpoint orchestrates a full onboarding workflow for new personnel. It ensures that the employee account is not only created but also fully configured for immediate use.\n\n" +
                        "#### **⚙️ Atomic Provisioning Workflow:**\n" +
                        "| Phase | Action | Logic |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Identity** | Account Creation | Generates an **ASP.NET Identity** user with secure password hashing. |\n" +
                        "| **2. Role Assignment** | Authorization | Automatically assigns the `User` role (or `Admin` if name is 'Admin'). |\n" +
                        "| **3. Scheduling** | Default Shift | Creates an initial **9:00 AM - 5:00 PM** shift entry automatically. |\n" +
                        "| **4. Integrity** | Transaction Guard | Wraps all steps in a DB transaction; fails all if one step fails. |\n\n" +
                        "#### **⚠️ Validation Rules:**\n" +
                        "* **Uniqueness**: Rejects duplicate `Email` or `Name` (Username).\n" +
                        "* **Geographical Linking**: Must provide a valid `BranchId` for attendance tracking.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(CreateUserDTO), typeof(CreateUserRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(CreateUserSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(CreateUserValidationErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(CreateUserDuplicateErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserDTO model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Invalid model state for user creation: {Errors}", string.Join("; ", errors));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid user data provided.",
                    Errors = errors
                });
            }

            try
            {
                var createdUser = await _unitOfWork.UsersServices.Create(model);

                if (!createdUser.IsAuthenticated)
                {
                    _logger.LogWarning("Failed to create user with email: {Email}. Reason: {Message}", model.Email, createdUser.Message);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = createdUser.Message
                    });
                }

                _logger.LogInformation("Successfully created user with ID: {UserId} and email: {Email}", createdUser.Id, createdUser.Email);
                return Ok(new
                {
                    Success = true,
                    Message = createdUser.Message,
                    Data = createdUser
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create user with email: {Email}. Error: {Message}", model?.Email, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while creating the user.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Get All Users

        [HttpGet]
        [Route("~/Users/GetAll")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetPersonnelDirectory",
            Summary = "Search and paginate through employee directory",
            Description = "### 🔍 Advanced Workforce Discovery\n\n" +
                        "Retrieves a paginated list of employees with support for multi-criteria filtering. This endpoint is designed for administrative dashboards to manage large workforce datasets efficiently.\n\n" +
                        "#### **⚙️ Search & Hydration Logic:**\n" +
                        "| Feature | Technical Implementation |\n" +
                        "| :--- | :--- |\n" +
                        "| **Flexible Filtering** | Uses an **'OR' logic sequence** across `Name`, `Email`, `NationalId`, and more. If multiple filters are provided, any match will return the record. |\n" +
                        "| **Data Hydration** | For every user found, the system performs sub-queries to fetch their active **Shifts**, **Branch details**, and **System Roles**. |\n" +
                        "| **Pagination** | Implements `.Skip()` and `.Take()` at the database level for optimized performance. |\n\n" +
                        "#### **📋 Query Capabilities:**\n" +
                        "* **Partial Matches**: `Name`, `Email`, and `PhoneNumber` support partial string matching (`.Contains()`).\n" +
                        "* **Exact Matches**: `Gender`, `Salary`, and `Dates` (Hiring/Birth) require exact values.\n\n" +
                        "> **Pro Tip:** If no filters are provided, the system returns all users sorted alphabetically by Name.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(PaginationDTO), typeof(UserSearchRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UserSearchSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UserSearchEmptyExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(UserSearchErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetUsers([FromQuery] PaginationDTO pagination)
        {
            try
            {
                var allUsers = await _unitOfWork.UsersServices.GetAllAsync(pagination);

                if (allUsers == null || !allUsers.Any())
                {
                    _logger.LogInformation("No users found in the system.");
                    return Ok(new
                    {
                        Success = true,
                        Message = "No users found.",
                        Data = new List<object>()
                    });
                }

                _logger.LogInformation("Successfully retrieved {UserCount} users.", allUsers.Count());
                return Ok(new
                {
                    Success = true,
                    Message = "Users retrieved successfully.",
                    Data = allUsers
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve users. Error: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving users.",
                    Error = ex.Message
                });
            }
        }
        #endregion

        #region Get User By ID

        [HttpGet]
        [Route("~/Users/GetById/{id}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.User}")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetEmployeeProfile",
            Summary = "Fetch comprehensive employee profile by Identity ID",
            Description = "### 👤 Unified Profile Retrieval\n\n" +
                        "Retrieves a detailed employee dossier combining identity credentials, geographic branch assignments, and scheduled work shifts into a single payload.\n\n" +
                        "#### **⚙️ Profile Reconstruction Logic:**\n" +
                        "| Data Source | Logic Applied |\n" +
                        "| :--- | :--- |\n" +
                        "| **Identity Store** | Fetches core attributes (`Email`, `Name`, `Salary`) from ASP.NET Identity. |\n" +
                        "| **Shift Resolver** | Maps and formats active assignments from the `EmployeeShifts` junction table to `H:mm` format. |\n" +
                        "| **Branch Locator** | Hydrates the profile with current Geo-fencing coordinates and allowed `Radius`. |\n\n" +
                        "#### **🔐 Security Policy:**\n" +
                        "* **Role Access**: Restricted to `Admin` for organizational auditing or `User` for self-profile retrieval.\n" +
                        "* **Fallback Logic**: If no branch or shifts are assigned, the respective objects will return `null` or an empty list without failing the request.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetUserByIdSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(GetUserNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var user = await _unitOfWork.UsersServices.GetByID(id);

                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found.", id);
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"User with ID '{id}' not found."
                    });
                }

                _logger.LogInformation("User with ID {UserId} retrieved successfully.", id);
                return Ok(new
                {
                    Success = true,
                    Message = user.Message ?? "User retrieved successfully.",
                    Data = user
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve user with ID: {UserId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while retrieving the user.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Get Employees By Branch ID

        [HttpGet]
        [Route("~/Users/GetEmployeesByBranchId/{BranchId}")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetEmployeesByBranch",
            Summary = "Retrieve all employees assigned to a specific branch",
            Description = "### 🏢 Branch-Level Workforce Retrieval\n\n" +
                          "Fetches a comprehensive list of all personnel linked to a specific organizational unit (Branch). This endpoint is essential for branch managers to monitor their local workforce and schedules.\n\n" +
                          "#### **⚙️ Retrieval & Mapping Engine:**\n" +
                          "| Process | Description |\n" +
                          "| :--- | :--- |\n" +
                          "| **Branch Filtering** | Performs an optimized SQL query to filter the `AspNetUsers` store by `BranchId`. |\n" +
                          "| **Deep Hydration** | For each employee found, the system resolves their specific **Shifts** (formatted to `H:mm`) and confirms their **Branch details**. |\n" +
                          "| **Role Resolution** | Asynchronously fetches assigned system roles for every user in the list. |\n\n" +
                          "#### **⚠️ Constraints & Validation:**\n" +
                          "* **ID Validation**: Rejects `BranchId` values less than or equal to zero (400 Bad Request).\n" +
                          "* **Empty State**: Returns a 404 Not Found if the branch exists but currently has no assigned employees.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetBranchEmployeesSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(BranchEmployeesNotFoundErrorExample))]
        [ProducesResponseType(typeof(List<AuthenticationDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeesByBranchId(int BranchId)
        {
            try
            {
                // Call the GetEmployeesByBranchId service method
                var employees = await _unitOfWork.UsersServices.GetEmployeesByBranchId(BranchId);
                // Check if the result is null or empty
                if (employees == null || !employees.Any())
                {
                    return NotFound(new { Message = $"No employees found for BranchId: {BranchId}" });
                }
                // Return the result as a 200 OK response
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Log the error and return a 500 Internal Server Error response
                _logger.LogError(ex, "Error retrieving employees for BranchId: {BranchId}", BranchId);
                return StatusCode(500, new { Message = "An error occurred while retrieving employees." });
            }
        }

        #endregion

        #region Get Employee Vacations

        [HttpGet]
        [Route("~/Users/EmployeeVacations/{EmployeeId}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.User}")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetEmployeeVacationBalance",
            Summary = "Retrieve detailed vacation consumption for an employee",
            Description = "### 🌴 Vacation Analytics Engine\n\n" +
                          "Calculates and retrieves the total vacation days consumed by an employee within a specific month and year. The engine dynamically converts logged hours into 'Work Days' based on the system's global settings.\n\n" +
                          "#### **⚙️ Calculation Logic:**\n" +
                          "| Factor | Logic Applied |\n" +
                          "| :--- | :--- |\n" +
                          "| **Hour-to-Day Ratio** | Divides total vacation hours by `NumberOfDayWorkingHours` defined in **General Settings**. |\n" +
                          "| **Time-Bound Filter** | Automatically defaults to the **Current Month/Year** if not explicitly provided in the query string. |\n" +
                          "| **Data Aggregation** | Groups all vacation entries for the period to provide a summarized `TotalVacationDays` count. |\n\n" +
                          "#### **⚠️ Operational Constraints:**\n" +
                          "* **Dependency**: Requires `GeneralSettings` to be configured; otherwise, the calculation will fail.\n" +
                          "* **Localization**: Dates in the details list are formatted as `yyyy-MM-dd` for frontend consistency.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetVacationsSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(VacationNotFoundErrorExample))]
        [ProducesResponseType(typeof(EmployeeVacationsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EmployeeVacations(string EmployeeId,[FromQuery] ParamDTO dto)
        {
            try
            {
                // Call the GetEmployeeVacations service method
                var employeeVacations = await _unitOfWork.VacationService.GetEmployeeVacations(EmployeeId,dto);

                // Check if the result is null or empty
                if (employeeVacations == null || (employeeVacations.TotalVacationDays == 0 && employeeVacations.EmployeeVacationDetails == null))
                {
                    return NotFound(new { Message = $"No vacation records found for EmployeeId: {EmployeeId}" });
                }

                // Return the result as a 200 OK response
                return Ok(employeeVacations);
            }
            catch (Exception ex)
            {
                // Log the error and return a 500 Internal Server Error response
                _logger.LogError(ex, "Error retrieving vacation details for EmployeeId: {EmployeeId}", EmployeeId);
                return StatusCode(500, new { Message = "An error occurred while retrieving vacation details." });
            }
        }

        #endregion

        #region Get All Employees Vacations
        [HttpGet]
        [Route("~/Users/GetAllEmployeesVacations")]
        [Authorize(Roles = Roles.Admin)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAllStaffVacations",
            Summary = "Generate a global vacation consumption report for all staff",
            Description = "### 📊 Organizational Vacation Audit\n\n" +
                          "Generates a high-level summary of vacation usage across the entire workforce. It calculates the total days taken by each employee within the specified billing month.\n\n" +
                          "#### **⚙️ Reporting Intelligence:**\n" +
                          "| Feature | Logic | Purpose |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **Cross-Reference** | Matches `EmployeeVacation` logs with `AspNetUsers` profiles. | Validates record ownership and display names. |\n" +
                          "| **Dynamic Ratio** | Uses `GeneralSettings.NumberOfDayWorkingHours` for conversion. | Ensures calculations respect the latest corporate policy. |\n" +
                          "| **Smart Pagination** | Filters records in memory first, then paginates the resulting unique employee list. | Optimizes DB performance for heavy reporting months. |\n\n" +
                          "#### **🔐 Admin Constraints:**\n" +
                          "* **Authorization**: Strictly limited to the `Admin` role.\n" +
                          "* **Period Defaulting**: If `Month`/`Year` are omitted, the report automatically generates for the **current calendar month**.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(ParamDTO), typeof(ReportParamRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AllVacationsSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(AllVacationsNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AllEmployeesVacations([FromQuery]ParamDTO dto)
        {
            try
            {
                // Call the GetAllEmployeesVacations service method
                var allEmployeesVacations = await _unitOfWork.VacationService.GetAllEmployeesVacations(dto);
                // Check if the result is null or empty
                if (allEmployeesVacations == null || !allEmployeesVacations.Any())
                {
                    return NotFound(new { Message = "No vacation records found for any employee." });
                }
                var vacationDetails = allEmployeesVacations.Select(v => new
                {
                    v.EmployeeName,
                    v.TotalVacationDays,
                }).ToList();
                // Return the result as a 200 OK response
                return Ok(vacationDetails);
            }
            catch (Exception ex)
            {
                // Log the error and return a 500 Internal Server Error response
                _logger.LogError(ex, "Error retrieving all employees' vacation details.");
                return StatusCode(500, new { Message = "An error occurred while retrieving vacation details." });
            }
        }
        #endregion

        #region Get Employees Salaries
        [HttpGet]
        [Route("~/Users/GetAllEmployeesSalaries")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetAllStaffSalaries",
            Summary = "Retrieve a global net salary report for all employees",
            Description = "### 💰 Organizational Payroll Summary\n\n" +
                          "Fetches the pre-calculated net salary records for all employees within a specific fiscal month and year. This data is pulled from the finalized `EmployeeSalaries` ledger.\n\n" +
                          "#### **⚙️ Reporting Engine Logic:**\n" +
                          "| Process | Description |\n" +
                          "| :--- | :--- |\n" +
                          "| **Date Framing** | Automatically generates a start-to-end date range for the provided `Month`/`Year`. |\n" +
                          "| **Null Handling** | If no period is specified, the system defaults to the **current calendar month**. |\n" +
                          "| **Resource Mapping** | Joins salary logs with the `Users` table to resolve employee names. |\n\n" +
                          "#### **📋 Pagination & Sorting:**\n" +
                          "* **Order**: Results are sorted alphabetically by `EmployeeName` to facilitate manual auditing.\n" +
                          "* **Page Control**: Efficiently skips and takes records at the SQL level using `ParamDTO` inputs.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(ParamDTO), typeof(ReportParamRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(AllSalariesSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(SalariesNotFoundErrorExample))]
        [ProducesResponseType(typeof(List<EmployeesWithSalaryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EmployeesSalaries([FromQuery] ParamDTO dto)
        {
            try
            {
                // Call the GetEmployeesSalaries service method
                var employeesSalaries = await _unitOfWork.UsersServices.GetEmployeesSalaries(dto);
                // Check if the result is null or empty
                if (employeesSalaries == null || !employeesSalaries.Any())
                {
                    return NotFound(new { Message = "No salary records found for any employee." });
                }
                // Return the result as a 200 OK response
                return Ok(employeesSalaries);
            }
            catch (Exception ex)
            {
                // Log the error and return a 500 Internal Server Error response
                _logger.LogError(ex, "Error retrieving all employees' salary details.");
                return StatusCode(500, new { Message = "An error occurred while retrieving salary details." });
            }
        }
        #endregion

        #region Get Employee Salary Details

        [HttpGet]
        [Route("~/Users/EmployeeSalaryDetails/{EmployeeId}")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "GetDetailedPayrollSlip",
            Summary = "Generate a comprehensive salary breakdown for an employee",
            Description = "### 💳 Payroll Audit & Analysis Engine\n\n" +
                          "Calculates a detailed real-time payroll slip for an employee by auditing their monthly performance against corporate financial rules.\n\n" +
                          "#### **⚠️ Potential Errors:**\n" +
                          "| Status Code | Scenario | Reason |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **404 Not Found** | **Employee Missing** | The provided `EmployeeId` does not exist in the database. |\n" +
                          "| **500 Server Error** | **Settings Missing** | The system could not find `GeneralSettings` to calculate rates. |\n\n" +
                          "#### **⚙️ Calculation Logic:**\n" +
                          "* **Base Rate**: Derived from `BaseSalary` divided by effective working days.\n" +
                          "* **Deductions**: Calculated from late hours and unauthorized absence logs.\n" +
                          "* **Bonuses**: Includes Overtime, Sales Percentages, and Friday attendance premiums.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(GetSalaryDetailsSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(SalaryEmployeeNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status500InternalServerError, typeof(SalaryGeneralSettingsErrorExample))]
        [ProducesResponseType(typeof(SalaryDetailsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> EmployeeSalaryDetails(string EmployeeId, int? month = null, int? year = null)
        {
            try
            {
                // Call the GetEmployeeSalaryDetails service method
                var employeeSalaryDetails = await _unitOfWork.UsersServices.GetEmployeeSalaryDetails(EmployeeId, month, year);
                // Check if the result is null or empty
                if (employeeSalaryDetails == null)
                {
                    return NotFound(new { Message = $"No salary records found for EmployeeId: {EmployeeId}" });
                }
                // Return the result as a 200 OK response
                return Ok(employeeSalaryDetails);
            }
            catch (Exception ex)
            {
                // Log the error and return a 500 Internal Server Error response
                _logger.LogError(ex, "Error retrieving salary details for EmployeeId: {EmployeeId}", EmployeeId);
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        #endregion

        #region Edit User

        [HttpPut]
        [Route("~/Users/Edit")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "UpdateEmployeeProfile",
            Summary = "Update existing employee details",
            Description = "### 🔄 Dynamic Profile Synchronization\n\n" +
                            "Modifies an existing employee record in the Identity store and HR database. This endpoint supports **Partial Updates**, meaning only fields included in the request body will be overwritten.\n\n" +
                            "#### **⚙️ Update Intelligence:**\n" +
                            "| Field | Logic Applied |\n" +
                            "| :--- | :--- |\n" +
                            "| **Null Guard** | Fields sent as `null` or omitted are ignored, preserving existing database values. |\n" +
                            "| **Identity Sync** | Updating `Name` automatically synchronizes both `Name` and `UserName` properties. |\n" +
                            "| **Enum Validation** | The `Gender` string is strictly parsed against the system's `Gender` enum. |\n\n" +
                            "#### **⚠️ Constraints & Errors:**\n" +
                            "* **404 Not Found**: Returned if the `Id` does not match any user in the **ASP.NET Identity** system.\n" +
                            "* **400 Bad Request**: Triggered by invalid model state or unsupported `Gender` values.\n" +
                            "* **500 Server Error**: Occurs if the Identity `UpdateAsync` operation fails (e.g., duplicate email check).",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(UpdateUserDTO), typeof(EditUserRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(EditUserSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(EditUserNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(EditUserValidationErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Edit([FromBody] UpdateUserDTO model)
        {
           
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Invalid model state for user update with ID: {UserId}. Errors: {Errors}", model.Id, string.Join("; ", errors));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid user data provided.",
                    Errors = errors
                });
            }

            try
            {
                var result = await _unitOfWork.UsersServices.Edit(model);

                if (!result)
                {
                    _logger.LogWarning("User with ID {UserId} not found or could not be updated.", model.Id);
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"User with ID '{model.Id}' not found or could not be updated."
                    });
                }

                _logger.LogInformation("User with ID {UserId} updated successfully.", model.Id);
                return Ok(new
                {
                    Success = true,
                    Message = "User updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update user with ID: {UserId}. Error: {Message}", model.Id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the user.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Update Salary 

        [HttpPut]
        [Route("~/Users/UpdateSalary")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "ManualSalaryAdjustment",
            Summary = "Manually override employee net salary for a specific period",
            Description = "### 💰 Manual Payroll Correction\n\n" +
                          "Allows authorized administrators to manually adjust the final net salary record for an employee. This operation targets a specific billing cycle defined by the `Month` and `Year` parameters.\n\n" +
                          "#### **⚙️ Adjustment Intelligence:**\n" +
                          "| Logic | Description |\n" +
                          "| :--- | :--- |\n" +
                          "| **Temporal Locking** | The update only affects the record matching the exact `Month` and `Year` in the `EmployeeSalaries` ledger. |\n" +
                          "| **Non-Negative Guard** | Rejects any attempt to set a negative salary amount. |\n" +
                          "| **Direct Injection** | Bypasses standard system calculations (Overtime/Absence) for that specific record. |\n\n" +
                          "#### **⚠️ Operational Constraints:**\n" +
                          "* **404 Not Found**: Returned if no salary record has been generated yet for the specified period.\n" +
                          "* **Authorization**: Requires `Admin` privileges to maintain fiscal integrity.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(UpdateSalaryDTO), typeof(UpdateSalaryRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateSalarySuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(SalaryNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(SalaryValidationErrorExample))]

        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSalary([FromBody] UpdateSalaryDTO model, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Invalid model state for salary update with ID: {EmployeeId}. Errors: {Errors}", model?.EmployeeId, string.Join("; ", errors));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid salary data provided.",
                    Errors = errors
                });
            }

            try
            {
                var result = await _unitOfWork.UsersServices.UpdateNetSalary(model);

                if (result == "Salary updated successfully.")
                {
                    _logger.LogInformation("Employee with ID {EmployeeId} salary updated successfully.", model.EmployeeId);
                    return Ok(new
                    {
                        Success = true,
                        Message = result
                    });
                }

                if (result == "Employee not found.")
                {
                    _logger.LogWarning("Employee with ID {EmployeeId} not found.", model.EmployeeId);
                    return NotFound(new
                    {
                        Success = false,
                        Message = result
                    });
                }

                if (result == "Employee ID cannot be null or empty." || result == "Net salary cannot be negative.")
                {
                    _logger.LogWarning("Validation failed for salary update with ID: {EmployeeId}. Reason: {Message}", model?.EmployeeId, result);
                    return BadRequest(new
                    {
                        Success = false,
                        Message = result
                    });
                }

                // Handle exception messages
                _logger.LogError("Failed to update salary for employee with ID: {EmployeeId}. Reason: {Message}", model?.EmployeeId, result);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the employee salary.",
                    Error = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update salary for employee with ID: {EmployeeId}. Error: {Message}", model?.EmployeeId, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the employee salary.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Update User Work Statistics

        [HttpPut]
        [Route("~/Users/UpdateWorkStatistics")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutWorkStatistics",
            Summary = "Manually adjust employee work-hour logs",
            Description = "### ⏱️ Work Statistics Correction Hub\n\n" +
                          "This administrative endpoint allows for the direct modification of hour logs for absences, vacations, overtime, or lateness. It serves as an override mechanism for automated system logs.\n\n" +
                          "#### **⚙️ Processing Logic:**\n" +
                          "| Category | Target Table | Logic |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **Absent** | `EmployeeAbsents` | Filters by `EmployeeId` and exact `Date`. |\n" +
                          "| **Vacation** | `EmployeeVacations` | Updates hours for approved vacation entries. |\n" +
                          "| **Overtime/Late** | `EmployeeExtraAndLateHours` | Targets specific behavioral logs based on the `Type` string. |\n\n" +
                          "#### **⚠️ Critical Rules:**\n" +
                          "* **Temporal Precision**: The system matches the record based on the Day, Month, and Year components of the provided `Date`.\n" +
                          "* **Type Rigidity**: Only the four specified types are processed; others return a 400 error.\n" +
                          "* **Record Existence**: This is an **Update** operation; it will fail with 404 if a record for that date doesn't already exist.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(UpdateWorkStatisticsDTO), typeof(UpdateWorkStatsRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateWorkStatsSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(WorkStatsNotFoundErrorExample))]
        [SwaggerResponseExample(StatusCodes.Status400BadRequest, typeof(WorkStatsValidationErrorExample))]

        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateWorkStatistics([FromBody] UpdateWorkStatisticsDTO model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Invalid model state for work statistics update with ID: {EmployeeId}. Errors: {Errors}", model?.EmployeeId, string.Join("; ", errors));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid work statistics data provided.",
                    Errors = errors
                });
            }
            try
            {
                var result = await _unitOfWork.UsersServices.UpdateWorkStatisticsAsync(model);
                if (result == "Work statistics updated successfully.")
                {
                    _logger.LogInformation("Employee with ID {EmployeeId} work statistics updated successfully.", model.EmployeeId);
                    return Ok(new
                    {
                        Success = true,
                        Message = result
                    });
                }
                if (result == "Employee not found.")
                {
                    _logger.LogWarning("Employee with ID {EmployeeId} not found.", model.EmployeeId);
                    return NotFound(new
                    {
                        Success = false,
                        Message = result
                    });
                }
                // Handle exception messages
                _logger.LogError("Failed to update work statistics for employee with ID: {EmployeeId}. Reason: {Message}", model?.EmployeeId, result);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the employee work statistics.",
                    Error = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update work statistics for employee with ID: {EmployeeId}. Error: {Message}", model?.EmployeeId, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the employee work statistics.",
                    Error = ex.Message
                });
            }
        }
        #endregion

        #region Delete User

        [HttpDelete]
        [Route("~/Users/Delete/{id}")]
        [Authorize(Roles = Roles.Admin + "," + Roles.User)]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "TerminateUserAccount",
            Summary = "Permanently delete a user and all related work records",
            Description = "### ⚠️ Irreversible Account Termination\n\n" +
                        "Performs a multi-stage deletion process to remove a user from the system. This endpoint ensures that no residual data remains in junction tables.\n\n" +
                        "#### **⚙️ Atomic Cleanup Workflow:**\n" +
                        "| Phase | Target | Logic |\n" +
                        "| :--- | :--- | :--- |\n" +
                        "| **1. Relationship Cleanup** | `EmployeeShifts` | Removes all links between the employee and their work schedules. |\n" +
                        "| **2. Resource Cleanup** | `Shifts` | Deletes the specific shift configurations associated with this employee. |\n" +
                        "| **3. Identity Deletion** | `AspNetUsers` | Finalizes the process by deleting the core Identity account. |\n\n" +
                        "#### **🛡️ Transaction Integrity:**\n" +
                        "* **Rollback Guard**: If any stage fails (e.g., Identity error), the entire transaction is rolled back, preserving all records.\n" +
                        "* **Concurrency**: Logs a warning if the user is not found, returning a clean 404 response.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(DeleteUserSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(DeleteUserNotFoundErrorExample))]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                var result = await _unitOfWork.UsersServices.Delete(id);

                if (!result)
                {
                    _logger.LogWarning("User with ID {UserId} not found or could not be deleted.", id);
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"User with ID '{id}' not found or could not be deleted."
                    });
                }

                _logger.LogInformation("User with ID {UserId} deleted successfully.", id);
                return Ok(new
                {
                    Success = true,
                    Message = "User and associated records deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete user with ID: {UserId}. Error: {Message}", id, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while deleting the user.",
                    Error = ex.Message
                });
            }
        }

        #endregion

        #region Update Sales Percentage

        [HttpPut]
        [Route("~/Users/UpdateSalesPercentage")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json")]
        [Produces("application/json")]
        [SwaggerOperation(
            OperationId = "PutAdditionalIncentives",
            Summary = "Update or create additional salary incentives for an employee",
            Description = "### 📈 Incentive & Commission Management\n\n" +
                          "Manages the `AdditionalSalary` record for a specific employee. This endpoint allows administrators to inject sales-based bonuses and special Friday work rates into the payroll engine.\n\n" +
                          "#### **⚙️ Upsert Intelligence:**\n" +
                          "| Scenario | Action | Technical Result |\n" +
                          "| :--- | :--- | :--- |\n" +
                          "| **No existing record** | **Create** | Inserts a new `AdditionalSalary` entry for the specified Month/Year. |\n" +
                          "| **Record exists** | **Update** | Modifies the current `SalesPercentage` and `FridaySalary` values. |\n\n" +
                          "#### **⚖️ Financial Rules:**\n" +
                          "* **Temporal Scope**: The incentives are strictly tied to the provided `Month` and `Year` and will be picked up by the next salary calculation run.\n" +
                          "* **Defaulting**: If `FridaySalary` is not provided, it defaults to `0` to prevent calculation errors.",
            Tags = new[] { "2. Personnel & Organization" }
        )]
        [SwaggerRequestExample(typeof(UpdateSalesPresentageDTO), typeof(UpdateSalesRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(UpdateSalesSuccessExample))]
        [SwaggerResponseExample(StatusCodes.Status404NotFound, typeof(UpdateSalesNotFoundErrorExample))]

        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateSalesPercentage([FromBody] UpdateSalesPresentageDTO model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                _logger.LogWarning("Invalid model state for updating sales percentage with EmployeeId: {EmployeeId}. Errors: {Errors}", model?.EmployeeId, string.Join("; ", errors));
                return BadRequest(new
                {
                    Success = false,
                    Message = "Invalid sales percentage data provided.",
                    Errors = errors
                });
            }
            try
            {
                var result = await _unitOfWork.UsersServices.UpdateSalesPresentage(model);
                if (result == "Sales percentage updated successfully.")
                {
                    _logger.LogInformation("Sales percentage for employee with ID {EmployeeId} updated successfully.", model.EmployeeId);
                    return Ok(new
                    {
                        Success = true,
                        Message = result
                    });
                }
                if (result == "Employee not found.")
                {
                    _logger.LogWarning("Employee with ID {EmployeeId} not found.", model.EmployeeId);
                    return NotFound(new
                    {
                        Success = false,
                        Message = result
                    });
                }
                // Handle exception messages
                _logger.LogError("Failed to update sales percentage for employee with ID: {EmployeeId}. Reason: {Message}", model?.EmployeeId, result);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the sales percentage.",
                    Error = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update sales percentage for employee with ID: {EmployeeId}. Error: {Message}", model?.EmployeeId, ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    Success = false,
                    Message = "An error occurred while updating the sales percentage.",
                    Error = ex.Message
                });
            }
        }
        #endregion

    }
}
