namespace SchoolApi.dbModels.domain.Website
{
    public class RefreshToken
    {        
        public string? Id { get; set; }
        public string? UserName { get; set; }
        public DateTime IssuedTime { get; set; }
        public DateTime ExpiredTime { get; set; }
        public string? ProtectedTicket { get; set; }
        public bool IsLogout { get; set; }
        public bool IsActive { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

    }
}
