using System.ComponentModel.DataAnnotations;
namespace HRSystem.DTO.BranchDTOs
{
    public class AddBranchDTO
    {
        /// <summary> Unique descriptive name for the new branch. </summary>
        /// <example>Nasr City Hub</example>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary> GPS Latitude coordinate for the branch center point. </summary>
        /// <example>30.0444</example>
        [Range(-90, 90)]
        public double Latitude { get; set; }

        /// <summary> GPS Longitude coordinate for the branch center point. </summary>
        /// <example>31.2357</example>
        [Range(-180, 180)]
        public double Longitude { get; set; }

        /// <summary> The circular boundary radius (in meters) for valid attendance check-ins. </summary>
        /// <example>150.0</example>
        [Range(0, double.MaxValue)]
        public double Radius { get; set; }
    }
}
