using UnityEngine;
using UnityEngine.UI;

// ============================================================
//  KM 0 — DebugWhiteBox.cs
//
//  Adjunta este script al Canvas.
//  Al dar Play imprime en consola TODOS los objetos con
//  Image blanca o casi blanca que estén visibles.
//  Así identificamos el cuadro blanco de una vez.
// ============================================================

public class DebugWhiteBox : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("=== BUSCANDO IMÁGENES BLANCAS ===");

        Image[] todas = GetComponentsInChildren<Image>(true);
        foreach (var img in todas)
        {
            Color c = img.color;
            bool esBlanca = c.r > 0.7f && c.g > 0.7f && c.b > 0.7f && c.a > 0.3f;
            if (esBlanca)
            {
                Debug.Log("[BLANCO] " + GetRuta(img.gameObject) +
                          " | Color: " + c +
                          " | Activo: " + img.gameObject.activeInHierarchy);
            }
        }

        Debug.Log("=== FIN BÚSQUEDA ===");
    }

    private string GetRuta(GameObject go)
    {
        string ruta = go.name;
        Transform t = go.transform.parent;
        while (t != null)
        {
            ruta = t.name + "/" + ruta;
            t = t.parent;
        }
        return ruta;
    }
}