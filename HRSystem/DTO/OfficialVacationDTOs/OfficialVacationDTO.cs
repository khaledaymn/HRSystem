namespace HRSystem.DTO.OfficialVacationDTOs
{
    public class OfficialVacationDTO
    {
        /// <summary> The unique database identifier for the vacation. </summary>
        /// <example>15</example>
        public int Id { get; set; }

        /// <summary> The official name of the holiday. </summary>
        /// <example>Labor Day</example>
        public string? VacationName { get; set; }

        /// <summary> 
        /// The holiday date formatted as a string (yyyy/MM/dd).
        /// <br/>Internal logic parses this during updates.
        /// </summary>
        /// <example>2026/05/01</example>
        public string? VacationDay { get; set; }
    }
}
