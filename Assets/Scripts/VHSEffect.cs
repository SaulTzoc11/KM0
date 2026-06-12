using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class VHSEffect : MonoBehaviour
{
    [Header("Capas del efecto (asignar en Inspector)")]
    [SerializeField] private RectTransform scanlinesLayer;
    [SerializeField] private RectTransform redChannel;
    [SerializeField] private RectTransform blueChannel;
    [SerializeField] private RectTransform noiseLayer;

    [Header("Intensidad máxima de cada efecto")]
    [SerializeField] private float maxChromaticOffset = 18f;  // px de offset RGB
    [SerializeField] private float maxFlickerStrength = 0.35f; // Intensidad parpadeo
    [SerializeField] private float maxShakeAmount     = 6f;    // px de temblor
    [SerializeField] private float maxNoiseAlpha      = 0.18f;

    [Header("Velocidades")]
    [SerializeField] private float flickerSpeed   = 8f;
    [SerializeField] private float glitchInterval = 3f;  // Segundos entre glitches

    // Estado interno
    private float   _anxiety          = 0f;
    private float   _glitchTimer      = 0f;
    private bool    _glitching        = false;
    private Image   _redImg;
    private Image   _blueImg;
    private Image   _noiseImg;
    private Image   _scanlinesImg;
    private Texture2D _noiseTex;

    // Posición base de cada capa
    private Vector2 _redBase;
    private Vector2 _blueBase;

    // -------------------------------------------------------

    private void Awake()
    {
        // Obtener Images
        if (redChannel   != null) _redImg       = redChannel.GetComponent<Image>();
        if (blueChannel  != null) _blueImg      = blueChannel.GetComponent<Image>();
        if (noiseLayer   != null) _noiseImg     = noiseLayer.GetComponent<Image>();
        if (scanlinesLayer != null) _scanlinesImg = scanlinesLayer.GetComponent<Image>();

        // Guardar posiciones base
        if (redChannel  != null) _redBase  = redChannel.anchoredPosition;
        if (blueChannel != null) _blueBase = blueChannel.anchoredPosition;

        // Generar textura de ruido
        GenerarTexturaRuido();

        // Generar textura de scanlines
        GenerarTexturaScanlines();
    }

    private void OnEnable()
    {
        GameEvents.OnAnxietyChanged += ActualizarAnsiedad;
    }

    private void OnDisable()
    {
        GameEvents.OnAnxietyChanged -= ActualizarAnsiedad;
    }

    private void ActualizarAnsiedad(float nivel) => _anxiety = nivel;

    // -------------------------------------------------------
    //  Update principal
    // -------------------------------------------------------

    private void Update()
    {
        if (_anxiety <= 0.02f)
        {
            OcultarTodo();
            return;
        }

        AplicarScanlines();
        AplicarAberracionCromatica();
        AplicarParpadeo();
        AplicarRuido();
        ManejarGlitch();
    }

    // -------------------------------------------------------
    //  Scanlines — siempre visibles, intensidad crece con ansiedad
    // -------------------------------------------------------

    private void AplicarScanlines()
    {
        if (_scanlinesImg == null) return;
        float alpha = Mathf.Lerp(0.04f, 0.22f, _anxiety);
        _scanlinesImg.color = new Color(0, 0, 0, alpha);
        scanlinesLayer.gameObject.SetActive(true);
    }

    // -------------------------------------------------------
    //  Aberración cromática — canal rojo y azul separados
    // -------------------------------------------------------

    private void AplicarAberracionCromatica()
    {
        if (_anxiety < 0.3f)
        {
            if (redChannel  != null) redChannel.gameObject.SetActive(false);
            if (blueChannel != null) blueChannel.gameObject.SetActive(false);
            return;
        }

        float t      = (_anxiety - 0.3f) / 0.7f; // 0 a 1 dentro del rango 30-100%
        float offset = Mathf.Lerp(0f, maxChromaticOffset, t);

        // Añadir temblor aleatorio al offset para efecto más orgánico
        float jitter = _anxiety > 0.6f ?
            Random.Range(-2f, 2f) * (_anxiety - 0.6f) * 3f : 0f;

        if (redChannel != null)
        {
            redChannel.gameObject.SetActive(true);
            redChannel.anchoredPosition = new Vector2(
                _redBase.x + offset + jitter, _redBase.y);
            float alpha = Mathf.Lerp(0f, 0.25f, t);
            _redImg.color = new Color(1f, 0.85f, 0.85f, alpha * 0.5f);
        }

        if (blueChannel != null)
        {
            blueChannel.gameObject.SetActive(true);
            blueChannel.anchoredPosition = new Vector2(
                _blueBase.x - offset - jitter, _blueBase.y);
            float alpha = Mathf.Lerp(0f, 0.25f, t);
            _blueImg.color = new Color(0.85f, 0.85f, 1f,  alpha * 0.5f);
        }
    }

    // -------------------------------------------------------
    //  Parpadeo — Perlin noise para irregularidad natural
    // -------------------------------------------------------

    private void AplicarParpadeo()
    {
        if (_scanlinesImg == null || _anxiety < 0.2f) return;

        float noise    = Mathf.PerlinNoise(Time.time * flickerSpeed, 42f);
        float strength = Mathf.Lerp(0f, maxFlickerStrength, _anxiety);
        float delta    = (noise - 0.5f) * strength;

        // Oscurecer levemente toda la pantalla con el scanline overlay
        float baseAlpha = Mathf.Lerp(0.04f, 0.22f, _anxiety);
        _scanlinesImg.color = new Color(0, 0, 0,
            Mathf.Clamp(baseAlpha + delta, 0f, 0.5f));
    }

    // -------------------------------------------------------
    //  Ruido digital — píxeles aleatorios a alta ansiedad
    // -------------------------------------------------------

    private void AplicarRuido()
    {
        if (_noiseImg == null) return;

        if (_anxiety < 0.5f)
        {
            noiseLayer.gameObject.SetActive(false);
            return;
        }

        noiseLayer.gameObject.SetActive(true);
        float t     = (_anxiety - 0.5f) / 0.5f;
        float alpha = Mathf.Lerp(0f, maxNoiseAlpha, t);
        _noiseImg.color = new Color(1f, 1f, 1f, alpha);

        // Regenerar ruido periódicamente para que se vea animado
        if (Time.frameCount % 3 == 0) // cada 3 frames
            RegenerarRuido();
    }

    // -------------------------------------------------------
    //  Glitch — desplazamiento súbito de pantalla
    // -------------------------------------------------------

    private void ManejarGlitch()
    {
        if (_anxiety < 0.6f || _glitching) return;

        _glitchTimer -= Time.deltaTime;
        if (_glitchTimer <= 0f)
        {
            _glitchTimer = Random.Range(glitchInterval * 0.5f,
                                        glitchInterval * 1.5f);
            // Probabilidad de glitch proporcional a ansiedad
            if (Random.value < (_anxiety - 0.6f) * 2.5f)
                StartCoroutine(EjecutarGlitch());
        }
    }

    private IEnumerator EjecutarGlitch()
    {
        _glitching = true;
        float duracion = Random.Range(0.04f, 0.15f);
        float elapsed  = 0f;

        // Desplazar canales dramáticamente durante el glitch
        float glitchOffset = Random.Range(15f, maxChromaticOffset * 2f);
        if (redChannel  != null)
            redChannel.anchoredPosition  = new Vector2(_redBase.x  + glitchOffset, _redBase.y);
        if (blueChannel != null)
            blueChannel.anchoredPosition = new Vector2(_blueBase.x - glitchOffset, _blueBase.y);

        // Parpadeo de brillo
        while (elapsed < duracion)
        {
            elapsed += Time.deltaTime;
            if (_scanlinesImg != null)
                _scanlinesImg.color = new Color(0, 0, 0,
                    Random.Range(0f, 0.6f));
            yield return null;
        }

        // Restaurar posiciones
        if (redChannel  != null) redChannel.anchoredPosition  = _redBase;
        if (blueChannel != null) blueChannel.anchoredPosition = _blueBase;

        _glitching = false;
    }

    // -------------------------------------------------------
    //  Ocultar todo cuando ansiedad es 0
    // -------------------------------------------------------

    private void OcultarTodo()
    {
        if (scanlinesLayer != null) scanlinesLayer.gameObject.SetActive(false);
        if (redChannel     != null) redChannel.gameObject.SetActive(false);
        if (blueChannel    != null) blueChannel.gameObject.SetActive(false);
        if (noiseLayer     != null) noiseLayer.gameObject.SetActive(false);
    }

    // -------------------------------------------------------
    //  Generación de texturas procedurales
    // -------------------------------------------------------

    private void GenerarTexturaScanlines()
    {
        if (_scanlinesImg == null) return;
        int h  = 128;
        var tex = new Texture2D(4, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode   = TextureWrapMode.Repeat;

        for (int y = 0; y < h; y++)
        {
            Color c = (y % 2 == 0)
                ? new Color(0, 0, 0, 0.5f)
                : new Color(0, 0, 0, 0f);
            for (int x = 0; x < 4; x++) tex.SetPixel(x, y, c);
        }
        tex.Apply();

        _scanlinesImg.sprite = Sprite.Create(tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f), 100f);
        _scanlinesImg.type = Image.Type.Tiled;
    }

    private void GenerarTexturaRuido()
    {
        if (_noiseImg == null) return;
        _noiseTex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
        _noiseTex.filterMode = FilterMode.Point;
        RegenerarRuido();
        _noiseImg.sprite = Sprite.Create(_noiseTex,
            new Rect(0, 0, _noiseTex.width, _noiseTex.height),
            new Vector2(0.5f, 0.5f), 100f);
        _noiseImg.type = Image.Type.Tiled;
    }

    private void RegenerarRuido()
    {
        if (_noiseTex == null) return;
        var pixels = new Color[_noiseTex.width * _noiseTex.height];
        for (int i = 0; i < pixels.Length; i++)
        {
            float v = Random.value;
            pixels[i] = v > 0.92f
                ? new Color(v, v, v, 0.8f)   // píxel brillante
                : new Color(0, 0, 0, 0f);      // transparente
        }
        _noiseTex.SetPixels(pixels);
        _noiseTex.Apply();
    }
}