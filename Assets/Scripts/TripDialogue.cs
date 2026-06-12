using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "KM0/TripDialogue")]
public class TripDialogue : ScriptableObject
{
    [Header("Configuración")]
    public DialogueTrigger trigger;         // Cuándo ocurre
    public bool canBeInitiatedByDriver;     // El jugador puede iniciarlo
    public bool canBeInitiatedByPassenger;  // El pasajero lo inicia solo

    [Header("Condiciones")]
    [Range(0f, 1f)]
    public float minAnxiety;               // Ansiedad mínima para que ocurra
    public bool onlyForVisitors;           // Solo si el pasajero es visitante

    [Header("Líneas de diálogo")]
    public DialogueLine[] lines;

    [Header("Efecto en el juego")]
    public float anxietyChange;            // Cuánto cambia la ansiedad
    public int   reputationChange;         // Cambio en reputación
}

public enum DialogueTrigger
{
    Random,           // Aleatorio durante el viaje
    OnHighAnxiety,    // Cuando la ansiedad es alta
    OnZoneChange,     // Al cambiar de zona
    OnQTEFail,        // Tras fallar un QTE
    PlayerInitiated   // Solo cuando el jugador lo activa
}

[System.Serializable]
public class DialogueLine
{
    public DialogueSpeaker speaker;
    [TextArea] public string text;
    public Sprite passengerExpression;     // Qué expresión muestra el pasajero
    public float  displayDuration = 3f;   // Segundos que se muestra
    public bool   isAnomaly;              // ¿Esta línea revela algo extraño?
}

public enum DialogueSpeaker
{
    Passenger,   // El pasajero habla
    Driver,      // El conductor (jugador) habla
    Narrator     // Narración ambiental
}