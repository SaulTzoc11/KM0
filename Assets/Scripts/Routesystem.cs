using System.Collections.Generic;
using UnityEngine;


public class RouteSystem : MonoBehaviour
{
    public static RouteSystem Instance { get; private set; }

    [Header("Todas las zonas de la ciudad")]
    [SerializeField] private CityZone[] allZones;

    [Header("Zona inicial del taxi")]
    [SerializeField] private CityZone startZone;

    // Ruta actual del viaje
    public List<CityZone>     CurrentRoute     { get; private set; }
    public CityLocation       PickupLocation   { get; private set; }
    public CityLocation       DropoffLocation  { get; private set; }
    public CityZone           PickupZone       { get; private set; }
    public CityZone           DropoffZone      { get; private set; }
    public int                CurrentSegment   { get; private set; }

    // Evento cuando cambia de segmento (zona)
    public static event System.Action<CityZone> OnZoneChanged;
    public static event System.Action<RouteData> OnRouteGenerated;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    // -------------------------------------------------------
    //  Genera una ruta nueva para el pasajero actual
    // -------------------------------------------------------
    public RouteData GenerateRoute(Passengerdata passenger)
    {
        if (allZones == null || allZones.Length == 0)
        {
            Debug.LogWarning("[RouteSystem] No hay zonas configuradas.");
            return null;
        }

        // Zona de recogida — cercana a la posición actual del taxi
        PickupZone = ElegirZonaAleatoria(excluir: null);
        PickupLocation = ElegirLugar(PickupZone);

        // Zona de destino — diferente a la de recogida
        DropoffZone = ElegirZonaAleatoria(excluir: PickupZone);
        DropoffLocation = ElegirLugar(DropoffZone);

        // Generar ruta: tramos entre pickup y dropoff
        CurrentRoute = GenerarTramosRuta(PickupZone, DropoffZone);
        CurrentSegment = 0;

        var data = new RouteData
        {
            pickupZone      = PickupZone,
            pickupLocation  = PickupLocation,
            dropoffZone     = DropoffZone,
            dropoffLocation = DropoffLocation,
            route           = CurrentRoute
        };

        Debug.Log("[RouteSystem] Ruta generada: " +
                  PickupLocation.locationName + " → " +
                  DropoffLocation.locationName +
                  " (" + CurrentRoute.Count + " tramos)");

        OnRouteGenerated?.Invoke(data);
        return data;
    }

    // -------------------------------------------------------
    //  Avanzar al siguiente tramo de la ruta
    // -------------------------------------------------------
    public bool AvanzarSegmento()
    {
        if (CurrentRoute == null || CurrentSegment >= CurrentRoute.Count - 1)
            return false;

        CurrentSegment++;
        CityZone zonaActual = CurrentRoute[CurrentSegment];
        OnZoneChanged?.Invoke(zonaActual);

        Debug.Log("[RouteSystem] Nuevo tramo: " + zonaActual.zoneName +
                  " (" + CurrentSegment + "/" + (CurrentRoute.Count - 1) + ")");
        return true;
    }

    public CityZone GetZonaActual()
    {
        if (CurrentRoute == null || CurrentRoute.Count == 0) return startZone;
        return CurrentRoute[Mathf.Clamp(CurrentSegment, 0, CurrentRoute.Count - 1)];
    }

    // -------------------------------------------------------
    //  Helpers internos
    // -------------------------------------------------------

    private CityZone ElegirZonaAleatoria(CityZone excluir)
    {
        var disponibles = new List<CityZone>();
        foreach (var z in allZones)
            if (z != excluir) disponibles.Add(z);

        if (disponibles.Count == 0) return allZones[0];
        return disponibles[Random.Range(0, disponibles.Count)];
    }

    private CityLocation ElegirLugar(CityZone zona)
    {
        if (zona.locations == null || zona.locations.Length == 0)
            return new CityLocation
            {
                locationName    = zona.zoneName,
                locationAddress = "Zona " + zona.zoneName,
                locationDescription = zona.zoneDescription
            };

        return zona.locations[Random.Range(0, zona.locations.Length)];
    }

    private List<CityZone> GenerarTramosRuta(CityZone origen, CityZone destino)
    {
        var ruta = new List<CityZone>();
        ruta.Add(origen);

        // 1-3 zonas intermedias aleatorias
        int intermedias = Random.Range(1, 4);
        CityZone actual = origen;

        for (int i = 0; i < intermedias; i++)
        {
            // Preferir zonas conectadas, sino cualquiera
            CityZone siguiente = null;
            if (actual.connectedZones != null && actual.connectedZones.Length > 0)
            {
                var candidatas = new List<CityZone>();
                foreach (var z in actual.connectedZones)
                    if (z != destino && !ruta.Contains(z)) candidatas.Add(z);

                if (candidatas.Count > 0)
                    siguiente = candidatas[Random.Range(0, candidatas.Count)];
            }

            if (siguiente == null)
            {
                // Elegir cualquier zona no visitada
                var disponibles = new List<CityZone>();
                foreach (var z in allZones)
                    if (z != destino && !ruta.Contains(z)) disponibles.Add(z);

                if (disponibles.Count > 0)
                    siguiente = disponibles[Random.Range(0, disponibles.Count)];
            }

            if (siguiente != null)
            {
                ruta.Add(siguiente);
                actual = siguiente;
            }
        }

        ruta.Add(destino);
        return ruta;
    }
}

// -------------------------------------------------------
//  Datos de la ruta generada
// -------------------------------------------------------
[System.Serializable]
public class RouteData
{
    public CityZone     pickupZone;
    public CityLocation pickupLocation;
    public CityZone     dropoffZone;
    public CityLocation dropoffLocation;
    public List<CityZone> route;
}