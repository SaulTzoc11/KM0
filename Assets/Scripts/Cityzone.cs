using UnityEngine;
//  ScriptableObject que define una zona de la ciudad.
//  Cada zona tiene sus fondos, nombre, y lugares posibles.

[CreateAssetMenu(fileName = "NewZone", menuName = "KM0/CityZone")]
public class CityZone : ScriptableObject
{
    [Header("Identidad de la zona")]
    public string zoneName;               // "Centro Urbano"
    public Color  zoneColor;              // Color en el mapa
    [TextArea]
    public string zoneDescription;        // "Calles transitadas, neón y ruido"

    [Header("Fondos de esta zona (mínimo 2)")]
    public Sprite[] backgrounds;          // Fotos de calles de esta zona

    [Header("Lugares dentro de la zona")]
    public CityLocation[] locations;      // Lugares específicos

    [Header("Zonas vecinas (se puede viajar a ellas)")]
    public CityZone[] connectedZones;     // Zonas accesibles desde aquí

    [Header("Atmósfera")]
    [Range(0f, 1f)]
    public float dangerLevel;             // 0 = segura, 1 = peligrosa
    public float speedMultiplier = 1f;    // Modifica velocidad del parallax
}

// -------------------------------------------------------
//  Lugar específico dentro de una zona
// -------------------------------------------------------

[System.Serializable]
public class CityLocation
{
    public string locationName;           // "Hotel Noche Eterna"
    public string locationAddress;        // "Av. Central 42"
    [TextArea]
    public string locationDescription;   // Descripción para el celular
    public Sprite locationImage;          // Imagen del lugar (opcional)
}