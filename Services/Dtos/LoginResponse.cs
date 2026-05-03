namespace L3C2WebAPI.Services.Dtos
{
	public class LoginResponse
	{
		public bool Success { get; set; }
		public string Message { get; set; }
		public string Token { get; set; }
	}
}
