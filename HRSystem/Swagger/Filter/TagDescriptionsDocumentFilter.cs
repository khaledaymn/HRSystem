using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HRSystem.Swagger.Filter
{
    public class TagDescriptionsDocumentFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            var tagsToUpdate = new List<OpenApiTag>
            {
                new OpenApiTag
                {
                    Name = "1. Authentication & Account",
                    Description = "### 🔐 Identity & Access Management (IAM)\n\n" +
                                  "The central security backbone of the HRSystem, responsible for employee identity verification, secure session persistence, and role-based access control.\n\n" +
                                  "#### **🚀 Core Security Modules:**\n" +
                                  "| Module | Responsibility | Key Features |\n" +
                                  "| :--- | :--- | :--- |\n" +
                                  "| **Authentication** | Identity Validation | JWT Issuance, Auto-Admin Bootstrapping, & Secure Login. |\n" +
                                  "| **Password Recovery** | Account Restoration | SMTP-integrated Reset Tokens with URL Safety Encoding. |\n" +
                                  "| **Employee Context** | Profile Initialization | Returns Shift timings, Branch Geo-fencing, and Salary data upon login. |\n\n" +
                                  "#### **🛡️ Security Standards:**\n" +
                                  "* **JWT Bearer Protection**: All protected endpoints require a valid `Authorization: Bearer <token>` header.\n" +
                                  "* **Identity Core Integration**: Built on top of **ASP.NET Identity** for industry-standard credential hashing and security stamping.\n" +
                                  "* **Policy-Based Access**: Granular control over administrative vs. employee-level actions through system roles.\n\n" +
                                  "> **Pro Tip:** Successful authentication not only provides a token but also hydrates the client-side state with the employee's assigned **Geo-fencing** coordinates for attendance."
                },
                new OpenApiTag
                {
                    Name = "2. Personnel & Organization",
                    Description = "### 👥 Workforce & Infrastructure Governance\n\n" +
                                  "The administrative hub for managing the global employee directory and the physical organizational structure of the company.\n\n" +
                                  "#### **🚀 Core Management Modules:**\n" +
                                  "| Module | Responsibility | Key Features |\n" +
                                  "| :--- | :--- | :--- |\n" +
                                  "| **Employee Lifecycle** | Personnel Dossiers | CRUD operations, Identity synchronization, and Base Salary anchoring. |\n" +
                                  "| **Branch Network** | Spatial Infrastructure | GPS coordinate management and defined **Geo-fencing** perimeters (Radius). |\n" +
                                  "| **Access Control** | Role Orchestration | Granular permission management between Administrative and Staff levels. |\n\n" +
                                  "#### **📍 Infrastructure Standards:**\n" +
                                  "* **Geospatial Integrity**: Every branch center-point is defined by precision Latitude/Longitude to support the Attendance Engine.\n" +
                                  "* **Atomic Profiles**: Employee records are linked to specific branches and default work shifts upon creation.\n\n" +
                                  "> **Engineering Note:** Any modification to branch coordinates or radius parameters will propagate immediately, affecting all attendance validations for assigned personnel."
                },
                new OpenApiTag
                {
                    Name = "3. Precision Attendance Engine",
                    Description = "### ⏱️ Time-Tracking & GPS Governance\n\n" +
                                  "The high-precision analytical engine responsible for validating employee presence using geospatial verification and algorithmic shift-matching.\n\n" +
                                  "#### **🚀 Core Intelligence Infrastructure:**\n" +
                                  "| Feature | Technical Logic | Business Impact |\n" +
                                  "| :--- | :--- | :--- |\n" +
                                  "| **Geo-Fencing** | Real-time Haversine distance calculation against branch coordinates. | Eliminates proxy attendance and location fraud. |\n" +
                                  "| **Shift Auto-Discovery** | Dynamic matching logic that supports **Overnight (Cross-Midnight)** transitions. | Ensures accurate tracking for 24/7 operations. |\n" +
                                  "| **Lateness Auditor** | Automated 15-minute threshold detection with immediate 'Late Record' persistence. | Streamlines payroll deductions without manual review. |\n\n" +
                                  "#### **🏗️ Operational Capabilities:**\n" +
                                  "* **Immutable Check-ins**: Enforces a strict one-time entry rule per shift instance to ensure data integrity.\n" +
                                  "* **Check-out Dependencies**: Intelligent verification ensuring a check-out cannot exist without a verified check-in.\n" +
                                  "* **Administrative Correction**: Secure manual override tools for HR managers to adjust records for special cases.\n\n" +
                                  "> **Engineering Note:** The engine utilizes a 30-minute early-arrival window and a 60-minute late-departure cutoff to maintain high data cleanliness."
                },
                new OpenApiTag
                {
                    Name = "4. Compensation & Leave",
                    Description = "### 💰 Payroll & Vacation Governance\n\n" +
                                  "The financial heartbeat of the HR system, managing the delicate balance between employee attendance and fiscal compensation.\n\n" +
                                  "--- \n\n" +
                                  "#### **🚀 Core Operational Modules:**\n" +
                                  "| Module | Functional Scope | Key Outcomes |\n" +
                                  "| :--- | :--- | :--- |\n" +
                                  "| **Salary Matrix** | Base Salary + Overtime - Penalties | Automated Net Pay Calculation |\n" +
                                  "| **Leave Engine** | Official Holidays & Time-off Requests | Accurate Balance Deduction |\n" +
                                  "| **Fiscal Auditing** | Comprehensive Attendance Reports | Data-driven Financial Summaries |\n\n" +
                                  "#### **📌 Compliance Standards:**\n" +
                                  "* **Zero-Error Payroll**: Calculations are cross-referenced with real-time logs from the *Precision Attendance Engine*.\n" +
                                  "* **Statutory Alignment**: Official vacations are pre-configured to ensure legal holiday compliance.\n" +
                                  "* **Transparent Reporting**: Every deduction (Late) or incentive (Overtime) is logged with a clear audit trail.\n\n" +
                                  "> **Finance Note:** All financial calculations use high-precision decimals to ensure accuracy in currency conversion and final pay outputs."
                },
                new OpenApiTag
                {
                    Name = "5. System Core & Automation",
                    Description = "### ⚙️ Governance Settings & Background Jobs\n\n" +
                                  "The central nervous system of the application, responsible for enforcing global policies and orchestrating automated workflows.\n\n" +
                                  "--- \n\n" +
                                  "#### **🕹️ Administrative Control Center:**\n" +
                                  "| Component | Responsibility | Tech Stack |\n" +
                                  "| :--- | :--- | :--- |\n" +
                                  "| **Global Policy** | Lateness, absence, and working hour thresholds. | .NET Core Options Pattern |\n" +
                                  "| **Background Jobs** | Daily attendance auditing & auto-status updates. | **Hangfire** Server |\n" +
                                  "| **Internal Messaging** | System alerts, forget-leave notifications. | SignalR / Local Push |\n\n" +
                                  "#### **🤖 Automation Workflows:**\n" +
                                  "* **The Auditor**: A scheduled job that runs at `23:59` daily to flag missing check-outs as 'Forget Leave'.\n" +
                                  "* **Penalty Engine**: Automatically applies deductions based on the *Rate of Extra & Late Hour* defined in General Settings.\n" +
                                  "* **Event Dispatcher**: Triggers notifications to employees when their shift status is corrected by the system.\n\n" +
                                  "> **Engineering Note:** Background jobs are configured with a re-try policy to ensure data consistency even in case of transient database failures."
                }
            };

            foreach (var tag in tagsToUpdate)
            {
                var existingTag = swaggerDoc.Tags.FirstOrDefault(t => t.Name == tag.Name);

                if (existingTag != null)
                    existingTag.Description = tag.Description;
                else
                    swaggerDoc.Tags.Add(tag);
            }
        }
    }
}
