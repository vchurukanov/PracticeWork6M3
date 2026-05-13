namespace PracticeWork6.Models
{
    public class RealEstateObject
    {
        public int RealEstateObjectId { get; set; }

        public string Address { get; set; } = string.Empty;

        public string PropertyType { get; set; } = string.Empty;

        public decimal Area { get; set; }

        public decimal MonthlyPrice { get; set; }

        public bool IsRented { get; set; }

        public int OwnerId { get; set; }

        public Owner? Owner { get; set; }

        public int RentalStatusId { get; set; }

        public RentalStatus? RentalStatus { get; set; }

        public string OwnerName => Owner?.FullName ?? "";

        public string StatusName => RentalStatus?.Name ?? "";

        public string ShortInfo =>
            $"{Address} | {PropertyType} | {MonthlyPrice:0.00} грн | {StatusName}";

        public override string ToString()
        {
            return ShortInfo;
        }
    }
}