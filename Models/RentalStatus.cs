using System.Collections.Generic;

namespace PracticeWork6.Models
{
    public class RentalStatus
    {
        public int RentalStatusId { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<RealEstateObject> RealEstateObjects { get; set; }
            = new List<RealEstateObject>();

        public override string ToString()
        {
            return Name;
        }
    }
}