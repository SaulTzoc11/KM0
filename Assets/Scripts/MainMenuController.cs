using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


public class MainMenuController : MonoBehaviour
{
    [Header("Elementos visuales")]
    [SerializeField] private Image      backgroundImage;
    [SerializeField] private Sprite[]   backgroundSprites;  // Fondos rotativos
    [SerializeField] private Image      fadeOverlay;
    [SerializeField] private Image      staticOverlay;
    [SerializeField] private Image      scanlineOverlay;

    [Header("Textos")]
    [SerializeField] private TMP_Text   titleText;
    [SerializeField] private TMP_Text   subtitleText;
    [SerializeField] private TMP_Text   ambientText;
    [SerializeField] private TMP_Text   versionText;

    [Header("Botones")]
    [SerializeField] private Button     startButton;
    [SerializeField] private Button     continueButton;
    [SerializeField] private Button     quitButton;
    [SerializeField] private GameObject buttonPanel;

    [Header("Configuración")]
    [SerializeField] private string     gameSceneName = "MainScene";
    [SerializeField] private float      introDelay    = 1.5f;

    // Textos ambientales que aparecen uno por uno
    private static readonly string[] TextosAmbientales =
    {
        "Los trabajadores nocturnos saben la verdad.",
        "No todos los que suben son lo que parecen.",
        "Turno: 22:00 — 06:00.",
        "Mantén los ojos en el espejo.",
        "Algunos destinos no están en el mapa.",
        "¿Puedes confirmar su nombre?",
        "La ciudad duerme. Algo no lo hace.",
        "Km 0. El punto de partida. O el final.",
    };

    private int   _textoActual     = 0;
    private bool  _transitioning   = false;
    private float _bgTimer         = 0f;
    private int   _bgIndex         = 0;
    private float _staticTimer     = 0f;
    private Texture2D _noiseTex;

    // -------------------------------------------------------

    private void Start()
    {
        // Fade in inicial
        StartCoroutine(IntroSecuencia());

        // Botones
        startButton?.onClick.AddListener(OnStart);
        continueButton?.onClick.AddListener(OnContinue);
        quitButton?.onClick.AddListener(OnQuit);

        // Versión
        if (versionText != null) versionText.text = "v0.1 — DEMO";

        // Generar textura de ruido para el static
        GenerarRuido();

        // Ocultar botones al inicio
        if (buttonPanel != null) buttonPanel.SetActive(false);
    }

    private void Update()
    {
        if (_transitioning) return;
        RotarFondo();
        AnimarStatic();
    }

    // -------------------------------------------------------
    //  Secuencia de intro
    // -------------------------------------------------------

    private IEnumerator IntroSecuencia()
    {
        // Empezar con fade negro
        if (fadeOverlay != null) fadeOverlay.color = Color.black;
        if (titleText   != null) titleText.alpha   = 0f;
        if (subtitleText != null) subtitleText.alpha = 0f;
        if (ambientText  != null) ambientText.text  = "";

        yield return new WaitForSeconds(introDelay);

        // Fade in del fondo
        yield return StartCoroutine(FadeOverlay(1f, 0f, 1.2f));

        // Aparecer título con parpadeo
        yield return StartCoroutine(AparecerTitulo());

        yield return new WaitForSeconds(0.5f);

        // Subtítulo letra por letra
        if (subtitleText != null)
            yield return StartCoroutine(Typewriter(subtitleText,
                "Una noche. Cinco turnos. Ninguna garantía.", 0.05f));

        yield return new WaitForSeconds(0.8f);

        // Mostrar botones con fade
        if (buttonPanel != null)
        {
            buttonPanel.SetActive(true);
            yield return StartCoroutine(FadeCanvasGroup(buttonPanel, 0f, 1f, 0.6f));
        }

        // Iniciar ciclo de textos ambientales
        StartCoroutine(CicloTextosAmbientales());
    }

    private IEnumerator AparecerTitulo()
    {
        if (titleText == null) yield break;

        // Parpadeo de encendido estilo CRT
        for (int i = 0; i < 5; i++)
        {
            titleText.alpha = 1f;
            yield return new WaitForSeconds(0.08f);
            titleText.alpha = 0f;
            yield return new WaitForSeconds(0.05f);
        }
        titleText.alpha = 1f;

        // Leve parpadeo continuo — se maneja en coroutine separada
        StartCoroutine(ParpadeoTitulo());
    }

    private IEnumerator ParpadeoTitulo()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(3f, 8f));
            if (titleText == null) yield break;

            // Parpadeo súbito ocasional
            titleText.alpha = 0.3f;
            yield return new WaitForSeconds(0.05f);
            titleText.alpha = 1f;
            yield return new WaitForSeconds(0.02f);
            titleText.alpha = 0.6f;
            yield return new WaitForSeconds(0.03f);
            titleText.alpha = 1f;
        }
    }

    // -------------------------------------------------------
    //  Ciclo de textos ambientales
    // -------------------------------------------------------

    private IEnumerator CicloTextosAmbientales()
    {
        while (true)
        {
            if (ambientText == null) yield break;

            string texto = TextosAmbientales[_textoActual % TextosAmbientales.Length];
            _textoActual++;

            // Aparecer letra por letra
            yield return StartCoroutine(Typewriter(ambientText, texto, 0.04f));

            // Esperar
            yield return new WaitForSeconds(3f);

            // Desaparecer
            yield return StartCoroutine(FadeTexto(ambientText, 1f, 0f, 0.8f));
            ambientText.text = "";

            yield return new WaitForSeconds(1.5f);
        }
    }

    // -------------------------------------------------------
    //  Fondo rotativo entre sprites
    // -------------------------------------------------------

    private void RotarFondo()
    {
        if (backgroundImage == null || backgroundSprites == null
            || backgroundSprites.Length <= 1) return;

        _bgTimer += Time.deltaTime;
        if (_bgTimer >= 8f)
        {
            _bgTimer  = 0f;
            _bgIndex  = (_bgIndex + 1) % backgroundSprites.Length;
            StartCoroutine(CambiarFondo(backgroundSprites[_bgIndex]));
        }
    }

    private IEnumerator CambiarFondo(Sprite nuevo)
    {
        yield return StartCoroutine(FadeOverlay(0f, 0.8f, 0.4f));
        backgroundImage.sprite = nuevo;
        yield return StartCoroutine(FadeOverlay(0.8f, 0f, 0.4f));
    }

    // -------------------------------------------------------
    //  Efecto static VHS animado
    // -------------------------------------------------------

    private void AnimarStatic()
    {
        if (staticOverlay == null || _noiseTex == null) return;

        _staticTimer += Time.deltaTime;
        if (_staticTimer >= 0.05f) // actualizar cada 50ms
        {
            _staticTimer = 0f;
            RegenerarRuido();
        }
    }

    private void GenerarRuido()
    {
        if (staticOverlay == null) return;
        _noiseTex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        _noiseTex.filterMode = FilterMode.Point;
        RegenerarRuido();

        staticOverlay.sprite = Sprite.Create(_noiseTex,
            new Rect(0, 0, 64, 64), Vector2.one * 0.5f, 100f);
        staticOverlay.type  = Image.Type.Tiled;
        staticOverlay.color = new Color(1,1,1, 0.04f);
    }

    private void RegenerarRuido()
    {
        if (_noiseTex == null) return;
        var pixels = new Color[64 * 64];
        for (int i = 0; i < pixels.Length; i++)
        {
            float v = Random.value;
            pixels[i] = v > 0.95f
                ? new Color(v, v, v, 0.6f)
                : new Color(0,0,0,0);
        }
        _noiseTex.SetPixels(pixels);
        _noiseTex.Apply();
    }

    // -------------------------------------------------------
    //  Botones
    // -------------------------------------------------------

    public void OnStart()
    {
        if (_transitioning) return;
        StartCoroutine(TransicionAJuego(false));
    }

    public void OnContinue()
    {
        if (_transitioning) return;
        // Por ahora igual que Start — más adelante integrar guardado
        StartCoroutine(TransicionAJuego(true));
    }

    public void OnQuit()
    {
        if (_transitioning) return;
        StartCoroutine(SalirJuego());
    }

    private IEnumerator TransicionAJuego(bool continuar)
    {
        _transitioning = true;

        // Texto de carga
        if (ambientText != null)
        {
            ambientText.text = "";
            yield return StartCoroutine(Typewriter(ambientText,
                "Iniciando turno...", 0.05f));
        }

        yield return new WaitForSeconds(0.5f);

        // Fade a negro
        yield return StartCoroutine(FadeOverlay(0f, 1f, 1f));

        // Cargar escena por índice (1 = MainScene en Build Profiles)
        SceneManager.LoadScene(1);
    }

    private IEnumerator SalirJuego()
    {
        _transitioning = true;
        if (ambientText != null)
            yield return StartCoroutine(Typewriter(ambientText,
                "Fin del turno.", 0.06f));

        yield return new WaitForSeconds(0.8f);
        yield return StartCoroutine(FadeOverlay(0f, 1f, 1f));

        Application.Quit();
        Debug.Log("[MainMenu] Saliendo del juego.");
    }

    // -------------------------------------------------------
    //  Utilidades de animación
    // -------------------------------------------------------

    private IEnumerator Typewriter(TMP_Text campo, string texto, float vel)
    {
        campo.text = "";
        foreach (char c in texto)
        {
            campo.text += c;
            yield return new WaitForSeconds(vel);
        }
    }

    private IEnumerator FadeOverlay(float desde, float hasta, float dur)
    {
        if (fadeOverlay == null) yield break;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            fadeOverlay.color = new Color(0, 0, 0,
                Mathf.Lerp(desde, hasta, t / dur));
            yield return null;
        }
        fadeOverlay.color = new Color(0, 0, 0, hasta);
    }

    private IEnumerator FadeTexto(TMP_Text tmp, float desde, float hasta, float dur)
    {
        if (tmp == null) yield break;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            tmp.alpha = Mathf.Lerp(desde, hasta, t / dur);
            yield return null;
        }
        tmp.alpha = hasta;
    }

    private IEnumerator FadeCanvasGroup(GameObject go, float desde, float hasta, float dur)
    {
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        float t = 0f;
        cg.alpha = desde;
        while (t < dur)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(desde, hasta, t / dur);
            yield return null;
        }
        cg.alpha = hasta;
    }
}