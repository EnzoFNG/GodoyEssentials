using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class GeoPoint : ValueObject<GeoPoint>
{
    private GeoPoint()
    { }

    private GeoPoint(double latitude, double longitude) : base()
    {
        Latitude = latitude;
        Longitude = longitude;
        Validate();
    }

    public double Latitude { get; private set; }
    public double Longitude { get; private set; }

    public static GeoPoint Create(double latitude, double longitude)
    {
        var geoPoint = new GeoPoint(latitude, longitude);

        return geoPoint;
    }

    public override string ToString()
        => $"[ {Latitude.ToStringWithDots()}, {Longitude.ToStringWithDots()}]";

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires
            .IsBetween(Latitude, -90, 90, Key, LATITUDE_IS_OUT_OF_RANGE_MESSAGE)
            .IsBetween(Longitude, -180, 180, Key, LONGITUDE_IS_OUT_OF_RANGE_MESSAGE));
    }
}