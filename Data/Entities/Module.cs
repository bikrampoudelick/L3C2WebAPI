namespace L3C2WebAPI.Data.Entities
{
	public class Module
	{
		public int Id { get; set; }
		public string Title { get; set; }
		public double Credits { get; set; }
		public int CourseId { get; set; }
		public Course Course { get; set; }
	}
}
