using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UIAutoLayout : MonoBehaviour
{
    private void Awake()
    {
        ConfigurarCanvasScaler();
        ConfigurarTodosLosPaneles();
        Debug.Log("[UIAutoLayout] Layout v4 aplicado.");
    }

    private void ConfigurarCanvasScaler()
    {
        CanvasScaler s = GetComponent<CanvasScaler>();
        if (s == null) s = gameObject.AddComponent<CanvasScaler>();
        s.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.screenMatchMode     = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        s.matchWidthOrHeight  = 0.5f;
    }

    private void ConfigurarTodosLosPaneles()
    {
        // Estirar todos los hijos directos del Canvas a pantalla completa
        foreach (Transform hijo in transform)
        {
            RectTransform rt = hijo.GetComponent<RectTransform>();
            if (rt == null) continue;

            string nombre = hijo.gameObject.name;

            switch (nombre)
            {
                case "Background_Layer":
                    EstirarPantallaCompleta(rt);
                    QuitarFondo(hijo.gameObject);
                    ConfigurarBackground(hijo.gameObject);
                    break;

                case "Phone_Panel":
                    // PhoneController maneja su posición Y
                    // Solo aseguramos que el ancho y anchor sean correctos
                    rt.anchorMin = new Vector2(0.02f, 0f);
                    rt.anchorMax = new Vector2(0.50f, 0.90f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    ConfigurarPhonePanel(hijo.gameObject);
                    break;

                case "HUD_Panel":
                    rt.anchorMin = new Vector2(0f, 0.92f);
                    rt.anchorMax = new Vector2(1f, 1f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    SetFondo(hijo.gameObject, new Color(0, 0, 0, 0.7f));
                    ConfigurarHUD(hijo.gameObject);
                    break;

                case "PhoneHint":
                    rt.anchorMin = new Vector2(0f, 0f);
                    rt.anchorMax = new Vector2(0.3f, 0.06f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    var hint = hijo.GetComponent<TMP_Text>();
                    if (hint != null)
                    {
                        hint.text      = "[TAB] Ver solicitud de viaje";
                        hint.fontSize  = 22;
                        hint.color     = new Color(0.55f, 0.55f, 0.55f);
                        hint.alignment = TextAlignmentOptions.MidlineLeft;
                    }
                    break;

                case "Inspection_Panel":
                    EstirarPantallaCompleta(rt);
                    QuitarFondo(hijo.gameObject);
                    ConfigurarInspection(hijo.gameObject);
                    break;

                case "Question_Panel":
                    rt.anchorMin = new Vector2(0f, 0f);
                    rt.anchorMax = new Vector2(1f, 0.92f);
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                    SetFondo(hijo.gameObject, new Color(0.02f, 0.02f, 0.05f, 0.93f));
                    ConfigurarQuestionPanel(hijo.gameObject);
                    break;

                case "Summary_Panel":
                    EstirarPantallaCompleta(rt);
                    SetFondo(hijo.gameObject, new Color(0.03f, 0.03f, 0.03f, 0.97f));
                    ConfigurarSummary(hijo.gameObject);
                    break;

                case "Shop_Panel":
                    EstirarPantallaCompleta(rt);
                    SetFondo(hijo.gameObject, new Color(0.04f, 0.03f, 0.02f, 0.98f));
                    ConfigurarShop(hijo.gameObject);
                    break;

                case "GameOver_Panel":
                    EstirarPantallaCompleta(rt);
                    SetFondo(hijo.gameObject, new Color(0.02f, 0f, 0f, 0.98f));
                    break;
            }
        }

        // Estado inicial
        SetActivo("Question_Panel",   false);
        SetActivo("Summary_Panel",    false);
        SetActivo("GameOver_Panel",   false);
        SetActivo("Shop_Panel",       false);
        SetActivo("Trip_Panel",       true);
        SetActivo("HUD_Panel",        true);
        SetActivo("Background_Layer", true);
        SetActivo("Inspection_Panel", true);
        SetActivo("Phone_Panel",      true);

        // Transparentar Inspection_Panel
        var inspPanel = transform.Find("Inspection_Panel");
        if (inspPanel != null)
        {
            var img = inspPanel.GetComponent<Image>();
            if (img != null) img.color = new Color(0,0,0,0);
        }

        // Arreglar colores del AnxietyBar
        var anxBar = transform.Find("HUD_Panel/AnxietyBAR");
        if (anxBar == null) anxBar = transform.Find("HUD_Panel/AnxietyBar");
        if (anxBar != null)
        {
            var bg = anxBar.Find("Background");
            if (bg != null) { var i = bg.GetComponent<Image>(); if(i!=null) i.color = new Color(0.1f,0.1f,0.1f,0.7f); }
            var fill = anxBar.Find("Fill Area/Fill");
            if (fill != null) { var i = fill.GetComponent<Image>(); if(i!=null) i.color = new Color(0.8f,0.1f,0.1f,1f); }
            var handle = anxBar.Find("Handle Slide Area/Handle");
            if (handle != null) { var i = handle.GetComponent<Image>(); if(i!=null) i.color = new Color(0,0,0,0); }
        }
    }

    // -------------------------------------------------------
    //  Background Layer
    // -------------------------------------------------------
    private void ConfigurarBackground(GameObject go)
    {
        var bgImg = BuscarHijoNombre(go, "BackgroundImage");
        if (bgImg != null)
        {
            EstirarPantallaCompleta(bgImg.GetComponent<RectTransform>());
            var img = bgImg.GetComponent<Image>();
            if (img != null) { img.color = Color.white; img.preserveAspect = false; }
        }

        var psgImg = BuscarHijoNombre(go, "PassengerImage");
        if (psgImg != null)
        {
            // Centrado vertical, ocupa 50% del ancho
            var rt = psgImg.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.25f, 0f);
            rt.anchorMax = new Vector2(0.75f, 1f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = psgImg.GetComponent<Image>();
            if (img != null) { img.color = Color.white; img.preserveAspect = true; }
        }
    }

    // -------------------------------------------------------
    //  HUD
    // -------------------------------------------------------
    private void ConfigurarHUD(GameObject hud)
    {
        ConfigurarTextoHUD(hud, "NightText",
            new Vector2(0f, 0f), new Vector2(0.25f, 1f),
            36, new Color(0.95f, 0.8f, 0.2f), TextAlignmentOptions.MidlineLeft, 20);

        ConfigurarTextoHUD(hud, "MoneyText",
            new Vector2(0.375f, 0f), new Vector2(0.625f, 1f),
            36, new Color(0.3f, 0.95f, 0.4f), TextAlignmentOptions.Midline, 0);

        ConfigurarTextoHUD(hud, "ReputationText",
            new Vector2(0.75f, 0f), new Vector2(1f, 1f),
            36, new Color(0.95f, 0.25f, 0.25f), TextAlignmentOptions.MidlineRight, -20);
    }

    private void ConfigurarTextoHUD(GameObject padre, string nombre,
        Vector2 min, Vector2 max, int size, Color color,
        TextAlignmentOptions align, float offsetX)
    {
        var go = BuscarHijoNombre(padre, nombre);
        if (go == null) return;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = new Vector2(offsetX > 0 ? offsetX : 0, 0);
        rt.offsetMax = new Vector2(offsetX < 0 ? offsetX : 0, 0);
        var tmp = go.GetComponent<TMP_Text>();
        if (tmp == null) return;
        tmp.fontSize = size; tmp.color = color; tmp.alignment = align;
        tmp.enableAutoSizing = false;
    }

    // -------------------------------------------------------
    //  Phone Panel
    // -------------------------------------------------------
    private void ConfigurarPhonePanel(GameObject phone)
    {
        var frame = BuscarHijoNombre(phone, "PhoneFrame");
        if (frame == null) return;

        EstirarPantallaCompleta(frame.GetComponent<RectTransform>());
        SetFondo(frame, new Color(0.07f, 0.07f, 0.10f, 1f));

        var screen = BuscarHijoNombre(frame, "PhoneScreen");
        if (screen == null) return;

        var srt = screen.GetComponent<RectTransform>();
        srt.anchorMin = new Vector2(0.03f, 0.05f);
        srt.anchorMax = new Vector2(0.97f, 0.94f);
        srt.offsetMin = Vector2.zero; srt.offsetMax = Vector2.zero;
        SetFondo(screen, new Color(0.01f, 0.10f, 0.03f, 1f));

        // Header — fondo verde oscuro en PhoneScreen directamente por zona
        ConfigurarElementoScreen(screen, "AppHeader",
            new Vector2(0f, 0.88f), new Vector2(1f, 1f),
            "  KM0 APP  v1.2  ", 22,
            new Color(0.35f, 0.95f, 0.45f), TextAlignmentOptions.Midline);

        // Foto
        var foto = BuscarHijoNombre(screen, "PassengerPhoto");
        if (foto != null)
        {
            var rt = foto.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.04f, 0.52f);
            rt.anchorMax = new Vector2(0.50f, 0.87f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = foto.GetComponent<Image>();
            if (img != null) img.preserveAspect = true;
        }

        // Etiquetas y valores
        ConfigEtiqueta(screen, "NameLabel",  new Vector2(0.04f,0.44f), new Vector2(1f,0.51f), "NOMBRE:");
        ConfigValor   (screen, "NameValue",  new Vector2(0.04f,0.36f), new Vector2(1f,0.44f));
        ConfigEtiqueta(screen, "DestLabel",  new Vector2(0.04f,0.27f), new Vector2(1f,0.35f), "DESTINO:");
        ConfigValor   (screen, "DestValue",  new Vector2(0.04f,0.19f), new Vector2(1f,0.27f));
        ConfigEtiqueta(screen, "DescLabel",  new Vector2(0.04f,0.10f), new Vector2(1f,0.18f), "DESCRIPCION:");
        ConfigValor   (screen, "DescValue",  new Vector2(0.04f,0.02f), new Vector2(1f,0.10f));

        // Scanline overlay
        var scan = BuscarHijoNombre(screen, "ScanlineOverlay");
        if (scan != null)
        {
            EstirarPantallaCompleta(scan.GetComponent<RectTransform>());
            var img = scan.GetComponent<Image>();
            if (img != null) img.color = new Color(0, 0, 0, 0.12f);
        }

        // Homebar
        var hb = BuscarHijoNombre(frame, "Homebar");
        if (hb != null)
        {
            var rt = hb.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.3f, 0.01f);
            rt.anchorMax = new Vector2(0.7f, 0.04f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(hb, new Color(0.3f, 0.3f, 0.35f, 1f));
        }
    }

    private void ConfigurarElementoScreen(GameObject screen, string nombre,
        Vector2 min, Vector2 max, string texto, int size,
        Color color, TextAlignmentOptions align)
    {
        var go = BuscarHijoNombre(screen, nombre);
        if (go == null) return;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        var tmp = go.GetComponent<TMP_Text>();
        if (tmp == null) return;
        tmp.text = texto; tmp.fontSize = size; tmp.color = color;
        tmp.alignment = align; tmp.enableAutoSizing = false;
    }

    private void ConfigEtiqueta(GameObject screen, string nombre, Vector2 min, Vector2 max, string texto)
    {
        var go = BuscarHijoNombre(screen, nombre);
        if (go == null) return;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        var tmp = go.GetComponent<TMP_Text>();
        if (tmp == null) return;
        tmp.text = texto; tmp.fontSize = 18;
        tmp.color = new Color(0.35f, 0.85f, 0.42f);
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.enableAutoSizing = false;
    }

    private void ConfigValor(GameObject screen, string nombre, Vector2 min, Vector2 max)
    {
        var go = BuscarHijoNombre(screen, nombre);
        if (go == null) return;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min; rt.anchorMax = max;
        rt.offsetMin = new Vector2(8, 0); rt.offsetMax = Vector2.zero;
        var tmp = go.GetComponent<TMP_Text>();
        if (tmp == null) return;
        tmp.fontSize = 20;
        tmp.color = new Color(0.75f, 0.95f, 0.78f);
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.enableAutoSizing = false;
    }

    // -------------------------------------------------------
    //  Inspection Panel — solo botones, sin AppCard
    // -------------------------------------------------------
    private void ConfigurarInspection(GameObject panel)
    {
        var accept = BuscarHijoNombre(panel, "AcceptButton");
        if (accept == null) accept = BuscarHijoNombre(panel, "AceptButton");
        if (accept != null)
        {
            var rt = accept.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.28f, 0.04f);
            rt.anchorMax = new Vector2(0.50f, 0.13f);
            rt.pivot     = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var imgs = accept.GetComponents<Image>();
            foreach (var img in imgs) img.color = new Color(0.06f, 0.38f, 0.06f, 0.95f);
            SetTextoBoton(accept, "Abrir ventana", 20, new Color(0.85f, 1f, 0.85f));
        }

        var reject = BuscarHijoNombre(panel, "RejectButton");
        if (reject != null)
        {
            var rt = reject.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.56f, 0.04f);
            rt.anchorMax = new Vector2(0.78f, 0.13f);
            rt.pivot     = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var imgs = reject.GetComponents<Image>();
            foreach (var img in imgs) img.color = new Color(0.38f, 0.04f, 0.04f, 0.95f);
            SetTextoBoton(reject, "Ignorar / Alejarse", 20, new Color(1f, 0.8f, 0.8f));
        }
    }

    // -------------------------------------------------------
    //  Question Panel
    // -------------------------------------------------------
    private void ConfigurarQuestionPanel(GameObject panel)
    {
        string[] botones = {"QuestionButton_0","QuestionButton_1",
                             "QuestionButton_2","QuestionButton_3"};
        float[,] pos = {
            {0.02f,0.74f,0.44f,0.90f},
            {0.02f,0.52f,0.44f,0.68f},
            {0.02f,0.30f,0.44f,0.46f},
            {0.02f,0.08f,0.44f,0.24f}
        };

        for (int i = 0; i < botones.Length; i++)
        {
            var btn = BuscarHijoNombre(panel, botones[i]);
            if (btn == null) continue;
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(pos[i,0], pos[i,1]);
            rt.anchorMax = new Vector2(pos[i,2], pos[i,3]);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(btn, new Vector4(0.10f, 0.10f, 0.16f, 0.92f));
            SetTextoBoton(btn, "Pregunta " + (i+1), 24,
                new Color(0.9f, 0.78f, 0.25f));
        }

        var answer = BuscarHijoNombre(panel, "AnswerText");
        if (answer != null)
        {
            var rt = answer.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.46f, 0.20f);
            rt.anchorMax = new Vector2(0.98f, 0.95f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(answer, new Color(0.04f, 0.04f, 0.08f, 0.88f));
            var tmp = answer.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.fontSize = 26; tmp.color = new Color(0.88f, 0.84f, 0.65f);
                tmp.alignment = TextAlignmentOptions.TopLeft;
                tmp.enableAutoSizing = false;
                tmp.margin = new Vector4(12, 10, 12, 10);
            }
        }

        var bar = BuscarHijoNombre(panel, "SuspicionBar");
        if (bar != null)
        {
            var rt = bar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.46f, 0.10f);
            rt.anchorMax = new Vector2(0.98f, 0.18f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        var fa = BuscarHijoNombre(panel, "FinalAcceptButton");
        if (fa != null)
        {
            var rt = fa.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.46f, 0.01f);
            rt.anchorMax = new Vector2(0.71f, 0.09f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(fa, new Color(0.05f, 0.30f, 0.05f, 0.92f));
            SetTextoBoton(fa, "SUBIR AL TAXI", 22, new Color(0.8f, 1f, 0.8f));
            fa.SetActive(false);
        }

        var fd = BuscarHijoNombre(panel, "FinalDenyButton");
        if (fd != null)
        {
            var rt = fd.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.73f, 0.01f);
            rt.anchorMax = new Vector2(0.98f, 0.09f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(fd, new Color(0.30f, 0.03f, 0.03f, 0.92f));
            SetTextoBoton(fd, "DENEGAR ACCESO", 22, new Color(1f, 0.8f, 0.8f));
            fd.SetActive(false);
        }
    }

    // -------------------------------------------------------
    //  Summary Panel
    // -------------------------------------------------------
    private void ConfigurarSummary(GameObject panel)
    {
        var txt = BuscarHijoNombre(panel, "SummaryText");
        if (txt != null)
        {
            var rt = txt.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.12f, 0.22f);
            rt.anchorMax = new Vector2(0.88f, 0.82f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = txt.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.fontSize = 30; tmp.color = new Color(0.88f, 0.82f, 0.55f);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.enableAutoSizing = false;
            }
        }

        // Botón CONTINUAR — lado derecho
        var btn = BuscarHijoNombre(panel, "ContinueButton");
        if (btn != null)
        {
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.55f, 0.07f);
            rt.anchorMax = new Vector2(0.82f, 0.17f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(btn, new Color(0.12f, 0.12f, 0.20f, 0.95f));
            SetTextoBoton(btn, "CONTINUAR", 26, new Color(0.9f, 0.78f, 0.25f));
        }

        // Botón TIENDA — lado izquierdo
        var btnTienda = BuscarHijoNombre(panel, "ShopButton");
        if (btnTienda != null)
        {
            var rt = btnTienda.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.18f, 0.07f);
            rt.anchorMax = new Vector2(0.45f, 0.17f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(btnTienda, new Color(0.25f, 0.15f, 0.04f, 0.95f));
            SetTextoBoton(btnTienda, "TIENDA", 26, new Color(0.95f, 0.72f, 0.2f));
        }
    }

    // -------------------------------------------------------
    //  Shop Panel
    // -------------------------------------------------------
    private void ConfigurarShop(GameObject panel)
    {
        // Título
        var titulo = BuscarHijoNombre(panel, "ShopTitle");
        if (titulo != null)
        {
            var rt = titulo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.1f, 0.87f);
            rt.anchorMax = new Vector2(0.9f, 0.97f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = titulo.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.text = "— TIENDA —";
                tmp.fontSize = 42; tmp.color = new Color(0.95f, 0.72f, 0.2f);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.enableAutoSizing = false;
            }
        }

        // Saldo
        var saldo = BuscarHijoNombre(panel, "ShopMoneyText");
        if (saldo != null)
        {
            var rt = saldo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.35f, 0.80f);
            rt.anchorMax = new Vector2(0.65f, 0.88f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = saldo.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.fontSize = 28; tmp.color = new Color(0.3f, 0.95f, 0.4f);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.enableAutoSizing = false;
            }
        }

        // Mensaje de feedback
        var msg = BuscarHijoNombre(panel, "ShopMessageText");
        if (msg != null)
        {
            var rt = msg.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.1f, 0.73f);
            rt.anchorMax = new Vector2(0.9f, 0.80f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = msg.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.fontSize = 22; tmp.color = new Color(0.75f, 0.85f, 0.75f);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.enableAutoSizing = false;
            }
        }

        // --- Consumibles (fila superior) ---
        string[] consumibles  = { "BtnCafe", "BtnChicles", "BtnSandwich" };
        float[]  xMin         = { 0.05f,      0.37f,        0.69f };
        float[]  xMax         = { 0.33f,      0.63f,        0.95f };
        Color    colorConsumible = new Color(0.10f, 0.18f, 0.10f, 0.95f);

        for (int i = 0; i < consumibles.Length; i++)
        {
            var btn = BuscarHijoNombre(panel, consumibles[i]);
            if (btn == null) continue;
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(xMin[i], 0.44f);
            rt.anchorMax = new Vector2(xMax[i], 0.70f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(btn, colorConsumible);
            SetTextoBoton(btn, consumibles[i], 22, new Color(0.8f, 1f, 0.8f));
        }

        // --- Mejoras (fila inferior) ---
        string[] mejoras    = { "BtnLuzLED", "BtnEspejo" };
        float[]  mxMin      = { 0.08f,        0.52f };
        float[]  mxMax      = { 0.48f,        0.92f };
        Color    colorMejora = new Color(0.10f, 0.10f, 0.25f, 0.95f);

        for (int i = 0; i < mejoras.Length; i++)
        {
            var btn = BuscarHijoNombre(panel, mejoras[i]);
            if (btn == null) continue;
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(mxMin[i], 0.15f);
            rt.anchorMax = new Vector2(mxMax[i], 0.40f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(btn, colorMejora);
            SetTextoBoton(btn, mejoras[i], 22, new Color(0.8f, 0.8f, 1f));
        }

        // Botón Cerrar tienda
        var cerrar = BuscarHijoNombre(panel, "ShopCloseButton");
        if (cerrar != null)
        {
            var rt = cerrar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.35f, 0.02f);
            rt.anchorMax = new Vector2(0.65f, 0.12f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(cerrar, new Color(0.20f, 0.05f, 0.05f, 0.95f));
            SetTextoBoton(cerrar, "VOLVER AL RESUMEN", 22, new Color(1f, 0.75f, 0.75f));
        }
    }

    // -------------------------------------------------------
    //  Trip Panel
    // -------------------------------------------------------
    private void ConfigurarTripPanel(GameObject panel)
    {
        // RoadView — pantalla completa
        var roadView = BuscarHijoNombre(panel, "RoadView");
        if (roadView != null) EstirarPantallaCompleta(roadView.GetComponent<RectTransform>());

        // RearView — pantalla completa + configurar hijos
        var rearView = BuscarHijoNombre(panel, "RearView");
        if (rearView != null)
        {
            EstirarPantallaCompleta(rearView.GetComponent<RectTransform>());

            // Fondo interior del taxi — pantalla completa
            var taxiInterior = BuscarHijoNombre(rearView, "TaxiInterior");
            if (taxiInterior != null)
            {
                EstirarPantallaCompleta(taxiInterior.GetComponent<RectTransform>());
                var img = taxiInterior.GetComponent<Image>();
                if (img != null) { img.color = Color.white; img.preserveAspect = false; }
            }

            // Pasajero en el asiento — centrado, ocupa 60% del ancho, parte inferior
            var passengerSeat = BuscarHijoNombre(rearView, "PassengerSeat");
            if (passengerSeat != null)
            {
                var rt = passengerSeat.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.20f, 0.0f);
                rt.anchorMax = new Vector2(0.80f, 0.85f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                var img = passengerSeat.GetComponent<Image>();
                if (img != null) { img.color = Color.white; img.preserveAspect = true; }
            }

            // Nombre del pasajero en vista trasera — esquina inferior izquierda
            var nameText = BuscarHijoNombre(rearView, "PassengerNameText");
            if (nameText != null)
            {
                var rt = nameText.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.02f, 0.03f);
                rt.anchorMax = new Vector2(0.55f, 0.11f);
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                var tmp = nameText.GetComponent<TMP_Text>();
                if (tmp != null)
                {
                    tmp.fontSize  = 28;
                    tmp.color     = new Color(0.9f, 0.78f, 0.25f);
                    tmp.alignment = TextAlignmentOptions.MidlineLeft;
                    tmp.enableAutoSizing = false;
                }
            }
        }

        // TransitionOverLay y MotionBlurOverlay — pantalla completa
        var trans = BuscarHijoNombre(panel, "TransitionOverLay");
        if (trans != null) { EstirarPantallaCompleta(trans.GetComponent<RectTransform>()); var i = trans.GetComponent<Image>(); if(i!=null) i.color=new Color(0,0,0,0); }
        var blur = BuscarHijoNombre(panel, "MotionBlurOverlay");
        if (blur != null) { EstirarPantallaCompleta(blur.GetComponent<RectTransform>()); var i = blur.GetComponent<Image>(); if(i!=null) i.color=new Color(1,1,1,0); }

        // RoadBackground — pantalla completa, debajo de todo
        var bg = BuscarHijoNombre(panel, "RoadBackground");
        if (bg != null)
        {
            EstirarPantallaCompleta(bg.GetComponent<RectTransform>());
            var img = bg.GetComponent<Image>();
            if (img != null) { img.color = Color.white; img.preserveAspect = false; }
        }

        // RoadBackgroundFade — pantalla completa, alpha 0
        var bgFade = BuscarHijoNombre(panel, "RoadBackgroundFade");
        if (bgFade != null)
        {
            EstirarPantallaCompleta(bgFade.GetComponent<RectTransform>());
            var img = bgFade.GetComponent<Image>();
            if (img != null) { img.color = new Color(1,1,1,0); img.preserveAspect = false; }
        }

        // ZoneInfoPanel — arriba izquierda
        var zonePanel = BuscarHijoNombre(panel, "ZoneInfoPanel");
        if (zonePanel != null)
        {
            var rt = zonePanel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0.88f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(zonePanel, new Color(0,0,0,0.6f));

            var zoneName = BuscarHijoNombre(zonePanel, "ZoneNameText");
            if (zoneName != null)
            {
                var rt2 = zoneName.GetComponent<RectTransform>();
                rt2.anchorMin = new Vector2(0f,0.5f); rt2.anchorMax = new Vector2(0.7f,1f);
                rt2.offsetMin = new Vector2(15,0); rt2.offsetMax = Vector2.zero;
                var tmp = zoneName.GetComponent<TMP_Text>();
                if (tmp != null) { tmp.fontSize=28; tmp.color=new Color(0.9f,0.75f,0.2f); tmp.enableAutoSizing=false; }
            }

            var segTxt = BuscarHijoNombre(zonePanel, "SegmentText");
            if (segTxt != null)
            {
                var rt2 = segTxt.GetComponent<RectTransform>();
                rt2.anchorMin = new Vector2(0.7f,0f); rt2.anchorMax = new Vector2(1f,1f);
                rt2.offsetMin = Vector2.zero; rt2.offsetMax = Vector2.zero;
                var tmp = segTxt.GetComponent<TMP_Text>();
                if (tmp != null) { tmp.fontSize=22; tmp.color=new Color(0.7f,0.7f,0.7f); tmp.alignment=TextAlignmentOptions.MidlineRight; tmp.enableAutoSizing=false; }
            }
        }

        // ProgressPanel — barra inferior
        var progPanel = BuscarHijoNombre(panel, "ProgressPanel");
        if (progPanel != null)
        {
            var rt = progPanel.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f,0f); rt.anchorMax = new Vector2(1f,0.06f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(progPanel, new Color(0,0,0,0.7f));
        }

        // QTE_Panel — esquina inferior derecha
        var qte = BuscarHijoNombre(panel, "QTE_Panel");
        if (qte != null)
        {
            var rt = qte.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.72f,0.30f); rt.anchorMax = new Vector2(0.98f,0.58f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(qte, new Color(0,0,0,0.85f));

            var keyTxt = BuscarHijoNombre(qte, "QTE_KeyText");
            if (keyTxt != null)
            {
                var rt2 = keyTxt.GetComponent<RectTransform>();
                rt2.anchorMin = new Vector2(0f,0.4f); rt2.anchorMax = new Vector2(1f,1f);
                rt2.offsetMin = Vector2.zero; rt2.offsetMax = Vector2.zero;
                var tmp = keyTxt.GetComponent<TMP_Text>();
                if (tmp != null) { tmp.fontSize=90; tmp.color=new Color(0.9f,0.75f,0.2f); tmp.alignment=TextAlignmentOptions.Center; tmp.enableAutoSizing=false; }
            }

            var timerBar = BuscarHijoNombre(qte, "QTE_TimerBar");
            if (timerBar != null)
            {
                var rt2 = timerBar.GetComponent<RectTransform>();
                rt2.anchorMin = new Vector2(0.05f,0.05f); rt2.anchorMax = new Vector2(0.95f,0.35f);
                rt2.offsetMin = Vector2.zero; rt2.offsetMax = Vector2.zero;
            }
        }

        // RearviewMirror — solo visible en vista frontal, esquina superior derecha
        var mirror = BuscarHijoNombre(panel, "RearviewMirror");
        if (mirror != null)
        {
            var rt = mirror.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.72f, 0.55f); rt.anchorMax = new Vector2(0.98f, 0.88f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(mirror, new Color(0.05f, 0.05f, 0.05f, 0.9f));
            // Configurar imagen del espejo si existe
            var mirrorImg = BuscarHijoNombre(mirror, "MirrorImage");
            if (mirrorImg != null)
            {
                EstirarPantallaCompleta(mirrorImg.GetComponent<RectTransform>());
                var img = mirrorImg.GetComponent<Image>();
                if (img != null) { img.color = Color.white; img.preserveAspect = true; }
            }
        }

        // TripResultText — centro pantalla, OCULTO al inicio
        var result = BuscarHijoNombre(panel, "TripResultText");
        if (result != null)
        {
            var rt = result.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.15f,0.35f); rt.anchorMax = new Vector2(0.85f,0.65f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(result, new Color(0,0,0,0.88f));
            var tmp = result.GetComponent<TMP_Text>();
            if (tmp != null) { tmp.fontSize=34; tmp.color=new Color(0.9f,0.78f,0.3f); tmp.alignment=TextAlignmentOptions.Center; tmp.enableAutoSizing=false; }
            result.SetActive(false); // Oculto hasta que termine el viaje
        }

        // DialoguePanel — franja inferior
        var dlg = BuscarHijoNombre(panel, "DialoguePanel");
        if (dlg != null)
        {
            var rt = dlg.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f,0f); rt.anchorMax = new Vector2(1f,0.28f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            SetFondo(dlg, new Color(0.02f,0.02f,0.05f,0.92f));

            var spk = BuscarHijoNombre(dlg, "SpeakerNameText");
            if (spk != null)
            {
                var rt2 = spk.GetComponent<RectTransform>();
                rt2.anchorMin = new Vector2(0.02f,0.65f); rt2.anchorMax = new Vector2(0.5f,0.95f);
                rt2.offsetMin = Vector2.zero; rt2.offsetMax = Vector2.zero;
                var tmp = spk.GetComponent<TMP_Text>();
                if (tmp != null) { tmp.fontSize=24; tmp.color=new Color(0.9f,0.75f,0.2f); tmp.alignment=TextAlignmentOptions.MidlineLeft; tmp.enableAutoSizing=false; }
            }

            var dtxt = BuscarHijoNombre(dlg, "DialogueText");
            if (dtxt != null)
            {
                var rt2 = dtxt.GetComponent<RectTransform>();
                rt2.anchorMin = new Vector2(0.02f,0.05f); rt2.anchorMax = new Vector2(0.98f,0.63f);
                rt2.offsetMin = Vector2.zero; rt2.offsetMax = Vector2.zero;
                var tmp = dtxt.GetComponent<TMP_Text>();
                if (tmp != null) { tmp.fontSize=26; tmp.color=new Color(0.88f,0.84f,0.72f); tmp.alignment=TextAlignmentOptions.TopLeft; tmp.enableAutoSizing=false; }
            }
        }

        // ControlsHint — esquina inferior izquierda
        var hint = BuscarHijoNombre(panel, "ControlsHint");
        if (hint != null)
        {
            var rt = hint.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f,0.28f); rt.anchorMax = new Vector2(0.5f,0.35f);
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var tmp = hint.GetComponent<TMP_Text>();
            if (tmp != null) { tmp.fontSize=18; tmp.color=new Color(0.5f,0.5f,0.5f,0.8f); tmp.alignment=TextAlignmentOptions.MidlineLeft; tmp.enableAutoSizing=false; }
        }
    }

    // ===============================================================
    //  UTILIDADES
    // ===============================================================

    private void EstirarPantallaCompleta(RectTransform rt)
    {
        if (rt == null) return;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.pivot     = new Vector2(0.5f, 0.5f);
    }

    private void SetFondo(GameObject go, Color c)
    {
        if (go == null) return;
        // Si el objeto tiene TMP_Text no se le puede agregar Image
        if (go.GetComponent<TMP_Text>() != null) return;
        var img = go.GetComponent<Image>();
        if (img == null) img = go.AddComponent<Image>();
        img.color = c;
    }

    private void SetFondo(GameObject go, Vector4 c)
        => SetFondo(go, new Color(c.x, c.y, c.z, c.w));

    private void QuitarFondo(GameObject go)
    {
        if (go == null) return;
        var img = go.GetComponent<Image>();
        if (img != null) img.color = new Color(0, 0, 0, 0);
    }

    private void SetTextoBoton(GameObject go, string texto, int size, Color color)
    {
        if (go == null) return;
        var tmp = go.GetComponentInChildren<TMP_Text>();
        if (tmp == null) return;
        tmp.text = texto; tmp.fontSize = size; tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = false;
    }

    private GameObject BuscarHijoNombre(GameObject padre, string nombre)
    {
        if (padre == null) return null;
        var t = padre.transform.Find(nombre);
        if (t == null)
            Debug.LogWarning("[UIAutoLayout] No encontré '" + nombre
                             + "' en " + padre.name);
        return t != null ? t.gameObject : null;
    }

    private void SetActivo(string nombre, bool activo)
    {
        var t = transform.Find(nombre);
        if (t != null) t.gameObject.SetActive(activo);
    }
}