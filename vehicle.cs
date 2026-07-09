using System;
namespace ParkingGarage.vehicle;
abstract class Vehicle
{
    int VehicleNumber {  get; }
    DateTime CheckInTime { get; }
    DateTime CheckOutTime { get; }
    double Payment {  get; }
    int HourlyRale { get; }
    protected Vehicle(int vehicleNumber, double payment, int hourlyRale)
    {
        VehicleNumber = vehicleNumber;
        Payment = payment;
        HourlyRale = hourlyRale;
    }
}
interface IPreOrder
{
    bool Reservation();
}
class RegularCar: Vehicle, IPreOrder
{
    public RegularCar(int vehicleNumber, double payment, int hourlyRale)
        : base(vehicleNumber, payment, hourlyRale)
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
    public DisabledCar(int vehicleNumber, double payment, int hourlyRale)
        : base(vehicleNumber, payment, hourlyRale)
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
    public Motorcycle(int vehicleNumber, double payment, int hourlyRale)
        : base(vehicleNumber, payment, hourlyRale)
    {
        hourlyRale = 8;
    }
}