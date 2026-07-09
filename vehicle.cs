using System;
namespace ParkingGarage.vehicle;
abstract class Vehicle
{
    int VehicleNumber {  get; }
    DateTime CheckInTime { get; set; }
    DateTime CheckOutTime { get; set;  }
    double Payment {  get; }
    int HourlyRale { get; }
    protected Vehicle(int vehicleNumber, double payment, int hourlyRale, DateTime checkInTime, DateTime checkOutTime)
    {
        VehicleNumber = vehicleNumber;
        Payment = payment;
        HourlyRale = hourlyRale;
        CheckInTime = checkInTime;
        CheckOutTime = checkOutTime;
    }
    public void getcheckInTime(DateTime checkInTime)
    {
        CheckInTime = checkInTime;
    }
    public void getcheckOutTime(DateTime checkOutTime)
    {
        CheckOutTime= checkOutTime;
    }

}
interface IPreOrder
{
    bool Reservation();
}
class RegularCar: Vehicle, IPreOrder
{
    public RegularCar(int vehicleNumber, double payment, int hourlyRale, DateTime checkInTime, DateTime checkOutTime)
        : base(vehicleNumber, payment, hourlyRale, checkInTime, checkOutTime)
    {
        hourlyRale = 15;
    }
    public bool Reservation()
    {
        return true;
    }
}
class DisabledCar: Vehicle, IPreOrder
{
    public DisabledCar(int vehicleNumber, double payment, int hourlyRale, DateTime checkInTime, DateTime checkOutTime)
        : base(vehicleNumber, payment, hourlyRale, checkInTime, checkOutTime)
    {
        hourlyRale = 5;
    }
    public bool Reservation()
    {
        return true;
    }
}
class Motorcycle: Vehicle
{
    public Motorcycle(int vehicleNumber, double payment, int hourlyRale, DateTime checkInTime, DateTime checkOutTime)
        : base(vehicleNumber, payment, hourlyRale, checkInTime, checkOutTime)
    {
        hourlyRale = 8;
    }
}