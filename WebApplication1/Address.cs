using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1
{
    public class Address
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
