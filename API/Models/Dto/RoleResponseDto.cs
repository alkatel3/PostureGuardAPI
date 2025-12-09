namespace API.Dtos
{
    public class RoleResponseDto
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public int TotalUsers { get; set; }
    }
}
