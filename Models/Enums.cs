namespace FuelStatusLK.Models
{
    public enum FuelType
    {
        Petrol92,
        Petrol95,
        Diesel,
        SuperDiesel,
        Kerosene
    }

    public enum FuelStatus
    {
        Available,
        Low,
        OutOfStock
    }

    public enum QueueLevel
    {
        Short,
        Medium,
        Long
    }
}