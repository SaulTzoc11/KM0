using UnityEngine;
using UnityEngine.UI;


public class PassengerFaceSystem : MonoBehaviour
{
    public static PassengerFaceSystem Instance { get; private set; }

    [Header("Imagen del pasajero en asiento trasero")]
    [SerializeField] private Image passengerImage;

    [Header("Expresiones del pasajero actual")]
    [SerializeField] private Sprite[] normalExpressions;    // Ansiedad 0-30%
    [SerializeField] private Sprite[] uncomfortExpressions; // Ansiedad 30-60%
    [SerializeField] private Sprite[] strangeExpressions;   // Ansiedad 60-80%
    [SerializeField] private Sprite[] horrifyingExpressions;// Ansiedad 80-100%

    [Header("Configuración")]
    [SerializeField] private float changeInterval = 8f;     // Segundos entre cambios

    private bool  _active = false;
    private bool  _isVisitor = false;
    private float _changeTimer = 0f;
    private float _currentAnxiety = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnAnxietyChanged += ActualizarAnsiedad;
    }

    private void OnDisable()
    {
        GameEvents.OnAnxietyChanged -= ActualizarAnsiedad;
    }

    private void ActualizarAnsiedad(float nivel) => _currentAnxiety = nivel;

    public void Iniciar(bool esVisitante, Passengerdata data)
    {
        _active     = true;
        _isVisitor  = esVisitante;
        _changeTimer = changeInterval;

        // Cargar expresiones del PassengerData si las tiene
        // (por ahora usamos los arrays del Inspector)
        MostrarExpresionSegunAnsiedad();
    }

    public void Detener() => _active = false;

    private void Update()
    {
        if (!_active) return;

        _changeTimer -= Time.deltaTime;
        if (_changeTimer <= 0f)
        {
            _changeTimer = changeInterval;
            MostrarExpresionSegunAnsiedad();
        }
    }

    // -------------------------------------------------------
    //  Cambiar expresión según ansiedad
    // -------------------------------------------------------

    public void MostrarExpresionSegunAnsiedad()
    {
        Sprite[] pool = ObtenerPool(_currentAnxiety);
        if (pool == null || pool.Length == 0) return;

        Sprite nueva = pool[Random.Range(0, pool.Length)];
        if (passengerImage != null) passengerImage.sprite = nueva;
    }

    public void MostrarExpresion(Sprite expresion)
    {
        if (passengerImage != null && expresion != null)
            passengerImage.sprite = expresion;
    }

    private Sprite[] ObtenerPool(float ansiedad)
    {
        if (ansiedad >= 0.80f && horrifyingExpressions?.Length > 0)
            return horrifyingExpressions;
        if (ansiedad >= 0.60f && strangeExpressions?.Length > 0)
            return strangeExpressions;
        if (ansiedad >= 0.30f && uncomfortExpressions?.Length > 0)
            return uncomfortExpressions;
        return normalExpressions;
    }
}