using System.ComponentModel.DataAnnotations;
namespace CRUD.Models
{
	public class Attendance
	{
		[Key]
		public int AttendanceId { get; set; }

		public int EmployeeId { get; set; }

		public Employee? Employee { get; set; }

		public DateTime AttendanceDate { get; set; }

		public string Status { get; set; }
	}
}
