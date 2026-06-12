using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class TripCameraSystem : MonoBehaviour
{
    public static TripCameraSystem Instance { get; private set; }

    [Header("Vistas")]
    [SerializeField] private GameObject roadView;      // Vista frontal (calle)
    [SerializeField] private GameObject rearView;      // Vista trasera (interior taxi)

    [Header("Elementos de la vista trasera")]
    [SerializeField] private Image taxiInteriorImage;  // Fondo interior del taxi
    [SerializeField] private Image passengerSeatImage; // Pasajero en el asiento

    [Header("Overlay de transición")]
    [SerializeField] private Image transitionOverlay;  // Image negro para fade
    [SerializeField] private Image motionBlurOverlay;  // Image blanco para blur

    [Header("Configuración de animación")]
    [SerializeField] private float fadeDuration    = 0.25f;
    [SerializeField] private float blurDuration    = 0.15f;
    [SerializeField] private float rotationTime    = 0.4f;

    // Estado
    public bool IsRearView { get; private set; } = false;
    private bool _transitioning = false;

    // Evento
    public static event System.Action<bool> OnViewChanged; // true = trasera

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void Start()
    {
        MostrarVista(false, animado: false);
    }

    // -------------------------------------------------------
    //  API pública
    // -------------------------------------------------------

    public void VoltearCamara()
    {
        if (_transitioning) return;
        StartCoroutine(TransicionVista(!IsRearView));
    }

    public void IrAlFrente()
    {
        if (_transitioning || !IsRearView) return;
        StartCoroutine(TransicionVista(false));
    }

    public void IrAtras()
    {
        if (_transitioning || IsRearView) return;
        StartCoroutine(TransicionVista(true));
    }

    // -------------------------------------------------------
    //  Animación de transición
    // -------------------------------------------------------

    private IEnumerator TransicionVista(bool irAtras)
    {
        _transitioning = true;

        // 1. Fade a negro
        yield return StartCoroutine(FadeOverlay(transitionOverlay, 0f, 1f, fadeDuration));

        // 2. Simular blur de rotación
        if (motionBlurOverlay != null)
        {
            motionBlurOverlay.color = new Color(1,1,1,0.6f);
            yield return new WaitForSeconds(blurDuration);
            motionBlurOverlay.color = new Color(1,1,1,0f);
        }

        // 3. Cambiar vista
        MostrarVista(irAtras, animado: false);
        yield return new WaitForSeconds(0.05f);

        // 4. Fade de regreso
        yield return StartCoroutine(FadeOverlay(transitionOverlay, 1f, 0f, fadeDuration));

        _transitioning = false;
        OnViewChanged?.Invoke(IsRearView);
    }

    private void MostrarVista(bool trasera, bool animado)
    {
        IsRearView = trasera;
        if (roadView != null) roadView.SetActive(!trasera);
        if (rearView != null) rearView.SetActive(trasera);
    }

    private IEnumerator FadeOverlay(Image overlay, float desde, float hasta, float duracion)
    {
        if (overlay == null) yield break;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(desde, hasta, t / duracion);
            overlay.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        overlay.color = new Color(0, 0, 0, hasta);
    }

    // -------------------------------------------------------
    //  Actualizar apariencia del pasajero en vista trasera
    // -------------------------------------------------------

    public void ActualizarPasajeroAsiento(Sprite sprite)
    {
        if (passengerSeatImage != null && sprite != null)
            passengerSeatImage.sprite = sprite;
    }

    public void SetInteriorTaxi(Sprite interior)
    {
        if (taxiInteriorImage != null && interior != null)
            taxiInteriorImage.sprite = interior;
    }
}