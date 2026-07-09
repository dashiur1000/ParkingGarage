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
    }
}