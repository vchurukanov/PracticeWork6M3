using System.Collections.Generic;

namespace PracticeWork6.Models
{
    public class Owner
    {
        public int OwnerId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public ICollection<RealEstateObject> RealEstateObjects { get; set; }
            = new List<RealEstateObject>();

        public override string ToString()
        {
            return FullName;
        }
    }
}