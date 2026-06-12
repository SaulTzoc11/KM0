using UnityEngine;
using UnityEngine.UI;

public class SceneBackground : MonoBehaviour
{
    [Header("Imágenes de la escena")]
    [SerializeField] private Image backgroundImage;   // Fondo de calle
    [SerializeField] private Image passengerImage;    // Pasajero en pantalla completa

    [Header("Fondos disponibles (asignar desde el Inspector)")]
    [SerializeField] private Sprite[] cityBackgrounds; // Tus fondos de calle

    private void OnEnable()
    {
        Passengergenerator.OnPassengerGenerated += ActualizarEscena;
    }

    private void OnDisable()
    {
        Passengergenerator.OnPassengerGenerated -= ActualizarEscena;
    }

    private void Start()
    {
        // Mostrar fondo aleatorio al iniciar
        if (cityBackgrounds != null && cityBackgrounds.Length > 0)
            backgroundImage.sprite = cityBackgrounds[Random.Range(0, cityBackgrounds.Length)];
    }

    private void ActualizarEscena(Passengerdata data)
    {
        // Cambiar fondo aleatorio por cada pasajero
        if (cityBackgrounds != null && cityBackgrounds.Length > 0)
            backgroundImage.sprite = cityBackgrounds[Random.Range(0, cityBackgrounds.Length)];

        // Mostrar el pasajero real a pantalla completa
        if (passengerImage != null)
        {
            passengerImage.sprite         = data.realPhoto;
            passengerImage.preserveAspect = true;
            passengerImage.gameObject.SetActive(true);
        }
    }
}