namespace ExpenseManager.Domain.Common;

public static class GeoUtils
{
    private const double EarthRadiusKm = 6371;

    /// <summary>Distancia en metros entre dos coordenadas usando la fórmula de Haversine.</summary>
    public static double HaversineDistanceMeters(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
    {
        var dLat = ToRad((double)(lat2 - lat1));
        var dLon = ToRad((double)(lon2 - lon1));
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(ToRad((double)lat1)) * Math.Cos(ToRad((double)lat2))
            * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var distanceKm = EarthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return distanceKm * 1000;
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;
}
