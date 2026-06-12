using UnityEngine;

[CreateAssetMenu(fileName = "NewPassenger", menuName = "KM0/PassengerData")]
public class Passengerdata : ScriptableObject
{
    [Header("--- Datos que muestra la App al jugador ---")]
    public string passengerName;        // Nombre en la app
    public Sprite appPhoto;             // Foto en la app
    public string appDestination;       // Destino en la app
    public string appDescription;       // "Hombre, 30s, traje azul"
 
    [Header("--- Lo que aparece realmente en la acera ---")]
    public Sprite realPhoto;            // Sprite real del personaje
 
    [Header("--- Tipo de pasajero ---")]
    public PassengerType passengerType; // Human o Visitor
 
    [Header("--- Respuestas al interrogatorio (exactamente 4) ---")]
    public QuestionAnswer[] answers;
}
 
// -------------------------------------------------------
//  Tipos y estructuras de apoyo
// -------------------------------------------------------
 
public enum PassengerType
{
    Human,
    Visitor
}
 
public enum QuestionType
{
    Destination,   // ¿A dónde se dirige?
    Name,          // ¿Puede confirmar su nombre?
    Origin,        // ¿De dónde viene?
    Empathy        // ¿Cómo estuvo su día?
}
 
[System.Serializable]
public class QuestionAnswer
{
    public QuestionType questionType;
 
    [TextArea]
    public string answerText;           // Lo que dice el pasajero
 
    public bool isAnomaly;              // true = esta respuesta delata al visitante
}
