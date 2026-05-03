namespace L3C2WebAPI.Data.Entities
{
	public class Student
	{
		public int Id { get; set; }
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public string Phone { get; set; }
		public DateTime DateOfBirth { get; set; }

		public Enrollment? Enrollment { get; set; }
	}
}
