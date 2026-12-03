using System;

public struct DeliveryCenter
{
    private Shipment[] _shipments;
    private int _count;

    public Shipment this[int index]
    {
        get
        {
            if (_shipments != null && index >= 0 && index < _count)
            {
                return _shipments[index];
            }

            return default(Shipment);
        }
        set
        {
            if (_shipments != null && index >= 0 && index < _count)
            {
                _shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            if (_shipments == null || string.IsNullOrWhiteSpace(trackingCode))
            {
                return default(Shipment);
            }

            for (int i = 0; i < _count; i++)
            {
                if (string.Equals(
                    _shipments[i].TrackingCode,
                    trackingCode,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return _shipments[i];
                }
            }

            return default(Shipment);
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (_shipments == null)
        {
            _shipments = new Shipment[10];
        }

        if (_count >= _shipments.Length)
        {
            return false;
        }

        _shipments[_count] = shipment;
        _count++;
        return true;
    }
}
