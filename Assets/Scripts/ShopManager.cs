using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("--- Panel de tienda ---")]
    [SerializeField] private GameObject shopPanel;

    [Header("--- Textos de UI ---")]
    [SerializeField] private TMP_Text dineroShopText;
    [SerializeField] private TMP_Text mensajeText;      // Feedback al comprar

    [Header("--- Botones de ítems ---")]
    [SerializeField] private Button btnCafe;
    [SerializeField] private Button btnChicles;
    [SerializeField] private Button btnSandwich;
    [SerializeField] private Button btnLuzLED;
    [SerializeField] private Button btnEspejo;

    [Header("--- Textos de botones (para marcar Agotado/Comprado) ---")]
    [SerializeField] private TMP_Text txtCafe;
    [SerializeField] private TMP_Text txtChicles;
    [SerializeField] private TMP_Text txtSandwich;
    [SerializeField] private TMP_Text txtLuzLED;
    [SerializeField] private TMP_Text txtEspejo;

    // -------------------------------------------------------
    //  Precios
    // -------------------------------------------------------

    private const float PrecioCafe      = 20f;
    private const float PrecioChicles   = 15f;
    private const float PrecioSandwich  = 40f;
    private const float PrecioLuzLED    = 60f;
    private const float PrecioEspejo    = 80f;

    // -------------------------------------------------------
    //  Estado de ítems de mejora (compra única)
    // -------------------------------------------------------

    public bool TieneLuzLED    { get; private set; } = false;
    public bool TieneEspejo    { get; private set; } = false;

    // -------------------------------------------------------
    //  Estado de consumibles activos (duran 1 noche)
    // -------------------------------------------------------

    public bool CafeActivo      { get; private set; } = false;
    public bool SandwichActivo  { get; private set; } = false;

    // -------------------------------------------------------
    //  Ciclo de vida
    // -------------------------------------------------------

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnTurnStart += AlIniciarNoche;
    }

    private void OnDisable()
    {
        GameEvents.OnTurnStart -= AlIniciarNoche;
    }

    // Al iniciar cada noche, consumibles de un solo uso se gastan
    private void AlIniciarNoche()
    {
        CafeActivo     = false;
        SandwichActivo = false;
    }

    // -------------------------------------------------------
    //  Abrir / cerrar tienda
    // -------------------------------------------------------

    public void AbrirTienda()
    {
        if (shopPanel != null) shopPanel.SetActive(true);
        ActualizarUI();
        MostrarMensaje("");
    }

    public void CerrarTienda()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
    }

    // -------------------------------------------------------
    //  Compras
    // -------------------------------------------------------

    public void ComprarCafe()
    {
        if (!GameManager.Instance.GastarDinero(PrecioCafe))
        {
            MostrarMensaje("No tienes suficiente dinero.");
            return;
        }
        CafeActivo = true;
        MostrarMensaje("Café comprado. Sin somnolencia esta noche.");
        ActualizarUI();
    }

    public void ComprarChicles()
    {
        if (!GameManager.Instance.GastarDinero(PrecioChicles))
        {
            MostrarMensaje("No tienes suficiente dinero.");
            return;
        }
        // Reduce ansiedad al instante
        if (AnxietySystem.Instance != null)
            AnxietySystem.Instance.ReducirAnsiedad(0.35f);

        MostrarMensaje("Chicles masticados. Te sientes menos tenso.");
        ActualizarUI();
    }

    public void ComprarSandwich()
    {
        if (!GameManager.Instance.GastarDinero(PrecioSandwich))
        {
            MostrarMensaje("No tienes suficiente dinero.");
            return;
        }
        SandwichActivo = true;
        MostrarMensaje("Sandwich comprado. Sin alucinaciones esta noche.");
        ActualizarUI();
    }

    public void ComprarLuzLED()
    {
        if (TieneLuzLED)
        {
            MostrarMensaje("Ya tienes la Luz LED instalada.");
            return;
        }
        if (!GameManager.Instance.GastarDinero(PrecioLuzLED))
        {
            MostrarMensaje("No tienes suficiente dinero.");
            return;
        }
        TieneLuzLED = true;
        MostrarMensaje("Luz LED instalada. Verás mejor el asiento trasero.");
        ActualizarUI();
    }

    public void ComprarEspejo()
    {
        if (TieneEspejo)
        {
            MostrarMensaje("Ya tienes el Espejo Gran Angular instalado.");
            return;
        }
        if (!GameManager.Instance.GastarDinero(PrecioEspejo))
        {
            MostrarMensaje("No tienes suficiente dinero.");
            return;
        }
        TieneEspejo = true;
        MostrarMensaje("Espejo instalado. Mayor campo de visión trasero.");
        ActualizarUI();
    }

    // -------------------------------------------------------
    //  UI
    // -------------------------------------------------------

    private void ActualizarUI()
    {
        float dinero = GameManager.Instance.Dinero;

        if (dineroShopText != null)
            dineroShopText.text = "Saldo: $" + dinero.ToString("F0");

        // Marcar mejoras ya compradas
        if (txtLuzLED  != null) txtLuzLED.text  = TieneLuzLED ? "Luz LED\n[YA INSTALADA]"         : "Luz LED\n$" + PrecioLuzLED;
        if (txtEspejo  != null) txtEspejo.text   = TieneEspejo ? "Espejo Gran Angular\n[YA INSTALADO]" : "Espejo Gran Angular\n$" + PrecioEspejo;

        // Consumibles: mostrar precio normal
        if (txtCafe     != null) txtCafe.text     = "Café\n$"     + PrecioCafe;
        if (txtChicles  != null) txtChicles.text  = "Chicles\n$"  + PrecioChicles;
        if (txtSandwich != null) txtSandwich.text = "Sandwich\n$" + PrecioSandwich;

        // Deshabilitar botones si no hay dinero
        if (btnCafe     != null) btnCafe.interactable     = dinero >= PrecioCafe;
        if (btnChicles  != null) btnChicles.interactable  = dinero >= PrecioChicles;
        if (btnSandwich != null) btnSandwich.interactable = dinero >= PrecioSandwich;
        if (btnLuzLED   != null) btnLuzLED.interactable   = !TieneLuzLED && dinero >= PrecioLuzLED;
        if (btnEspejo   != null) btnEspejo.interactable   = !TieneEspejo && dinero >= PrecioEspejo;
    }

    private void MostrarMensaje(string msg)
    {
        if (mensajeText != null) mensajeText.text = msg;
    }
}