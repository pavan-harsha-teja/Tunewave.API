namespace Tunewave.API.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        // Navigation property: users with this role
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
