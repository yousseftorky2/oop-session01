using System;

public struct Shipment
{
    private string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _description = value;
            }
        }
    }

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
            {
                _weight = value;
            }
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
            {
                _deliveryFee = value;
            }
        }
    }

    public DeliveryAddress Destination { get; set; }

    public decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5m); }
    }

    public Shipment(string trackingCode)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty.");
        }

        _trackingCode = trackingCode;
        _description = "Unknown";
        _weight = 1m;
        _deliveryFee = 50m;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
        {
            throw new ArgumentException("Tracking code cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.");
        }

        if (weight <= 0)
        {
            throw new ArgumentException("Weight must be greater than zero.");
        }

        if (deliveryFee <= 0)
        {
            throw new ArgumentException("Delivery fee must be greater than zero.");
        }

        _trackingCode = trackingCode;
        _description = description;
        _weight = weight;
        _deliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public void PrintShipment()
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Destination: " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
        Console.WriteLine("--------------------------------");
    }
}
