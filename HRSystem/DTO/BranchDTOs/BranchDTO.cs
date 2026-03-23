namespace HRSystem.DTO.BranchDTOs
{
    public class BranchDTO
    {
        /// <summary> Unique identifier for the branch. </summary>
        /// <example>1</example>
        public int Id { get; set; }

        /// <summary> Descriptive name of the location. </summary>
        /// <example>Main Headquarters</example>
        public string? Name { get; set; }

        /// <summary> GPS Latitude for Geo-fencing check-in. </summary>
        /// <example>30.0444</example>
        public double? Latitude { get; set; }

        /// <summary> GPS Longitude for Geo-fencing check-in. </summary>
        /// <example>31.2357</example>
        public double? Longitude { get; set; }

        /// <summary> Allowed radius in meters from the coordinates for valid attendance. </summary>
        /// <example>200.0</example>
        public double? Radius { get; set; }
    }
}
