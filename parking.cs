using ParkingGarage.vehicle;
using System;
namespace ParkingGarage.parking;

class Parking
{
    int AvailableSpaces { get; }
    int ReservedSpaces { get; }
    public Parking(int availableSpaces, int reservedSpaces)
    {
        AvailableSpaces = availableSpaces;
        ReservedSpaces = reservedSpaces;
        List<Vehicle> inParking = new List<Vehicle>();
        List<Vehicle> Reservations = new List<Vehicle>();
    }
}
interface IPaymentTerminal
{
    bool payment();
}
class CashTerminal: IPaymentTerminal
{
    public bool payment()
    {
        return true;
    }
}
class CreditTerminal:IPaymentTerminal
{
    public bool payment()
    {
        return true;
    }
}
class Reservations
{
    public bool addToReservations(Vehicle vehicle, List<Vehicle> list)
    {
        list.Add(vehicle);
        return true;
    }
    public bool exitFromReservations(Vehicle vehicle, List<Vehicle> list)
    {
        list.Remove(vehicle);
        return true;
    }
}
class ParkedVehicles
{
    public bool addToParkedVehicles(Vehicle vehicle, List<Vehicle> list)
    {
        list.Add(vehicle);
        return true;
    }
    public bool exitFromParkedVehicles(Vehicle vehicle, List<Vehicle> list)
    {
        list.Remove(vehicle);
        return true;
    }
}
