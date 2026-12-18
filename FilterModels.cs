using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StudentCabinetApp
{
    public class DisciplinesFilterState
    {
        public List<string> Departments { get; set; } = new List<string>();
        public int? MinCredits { get; set; }
        public int? MaxCredits { get; set; }
        public bool IsApplied { get; set; }

        public string ToRowFilter()
        {
            var parts = new List<string>();

            if (Departments.Count > 0)
            {
                var escaped = Departments.Select(d => $"'{d.Replace("'", "''")}'");
                parts.Add($"department IN ({string.Join(", ", escaped)})");
            }
            if (MinCredits.HasValue)
                parts.Add($"credits >= {MinCredits.Value.ToString(CultureInfo.InvariantCulture)}");
            if (MaxCredits.HasValue)
                parts.Add($"credits <= {MaxCredits.Value.ToString(CultureInfo.InvariantCulture)}");

            return string.Join(" AND ", parts);
        }
    }

    public class StudentsFilterState
    {
        public List<string> Groups { get; set; } = new List<string>();
        public int? MinCourse { get; set; }
        public int? MaxCourse { get; set; }
        public bool IsApplied { get; set; }

        public string ToRowFilter()
        {
            var parts = new List<string>();

            if (Groups.Count > 0)
            {
                var escaped = Groups.Select(g => $"'{g.Replace("'", "''")}'");
                parts.Add($"group_name IN ({string.Join(", ", escaped)})");
            }
            if (MinCourse.HasValue)
                parts.Add($"course_year >= {MinCourse.Value}");
            if (MaxCourse.HasValue)
                parts.Add($"course_year <= {MaxCourse.Value}");

            return string.Join(" AND ", parts);
        }
    }
}