using UnityEngine;
using UnityEngine.UI;

public class VhsScanlineEffect : MonoBehaviour
{
    [Header("Parpadeo de pantalla")]
    [SerializeField] private float flickerSpeed    = 3f;   // Qué tan rápido parpadea
    [SerializeField] private float flickerStrength = 0.04f; // Intensidad del parpadeo

    [Header("Líneas de escaneo (generadas por código)")]
    [SerializeField] private int   scanlineCount   = 60;   // Número de líneas
    [SerializeField] private Color scanlineColor   = new Color(0, 0, 0, 0.25f);

    private Image    _overlay;
    private float    _baseAlpha;
    private Material _material;

    private void Awake()
    {
        _overlay   = GetComponent<Image>();
        _baseAlpha = _overlay != null ? _overlay.color.a : 0.15f;

        // Crear textura de scanlines proceduralmente
        GenerarTexturaScanlines();
    }

    private void Update()
    {
        if (_overlay == null) return;

        // Parpadeo suave usando Perlin noise para que sea irregular
        float noise  = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        float alpha  = _baseAlpha + (noise - 0.5f) * flickerStrength;
        var   color  = _overlay.color;
        color.a      = Mathf.Clamp(alpha, 0f, 1f);
        _overlay.color = color;
    }

    private void GenerarTexturaScanlines()
    {
        if (_overlay == null) return;

        // Crear una textura con líneas horizontales alternas
        int texH   = scanlineCount * 2;
        var tex    = new Texture2D(4, texH, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode   = TextureWrapMode.Repeat;

        for (int y = 0; y < texH; y++)
        {
            Color pixelColor = (y % 2 == 0) ? scanlineColor : new Color(0, 0, 0, 0);
            for (int x = 0; x < 4; x++)
                tex.SetPixel(x, y, pixelColor);
        }
        tex.Apply();

        // Asignar la textura al sprite del Image
        _overlay.sprite = Sprite.Create(tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f), 100f);

        _overlay.type = Image.Type.Tiled;
    }
}