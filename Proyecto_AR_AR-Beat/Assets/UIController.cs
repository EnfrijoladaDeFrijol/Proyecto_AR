using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("--- Tutorial Inicial ---")]
    public GameObject panelTutorialCompleto;
    public GameObject[] slides;
    public Button botonSiguiente;
    public Button botonAtras;
    public Button botonEmpezar;
    public Image[] dots;
    public Sprite dotActivo;
    public Sprite dotInactivo;

    [Header("--- UI del Juego ---")]
    public GameObject botonCambiarKit; 
    public GameObject botonAyuda;

    [Header("--- Pantalla de Ayuda (Mezcla) ---")]
    public GameObject panelAyudaMezcla; // ¡NUEVO! Aquí va tu nuevo panel

    private int slideActual = 0;

    void Start()
    {
        // 1. Iniciamos mostrando el Tutorial
        MostrarSlide(0);
        panelTutorialCompleto.SetActive(true);

        // 2. Ocultamos todo lo demás
        if (botonCambiarKit != null) botonCambiarKit.SetActive(false);
        if (botonAyuda != null) botonAyuda.SetActive(false);
        if (panelAyudaMezcla != null) panelAyudaMezcla.SetActive(false);
    }

    // --- Funciones para la Nueva Ayuda de Mezcla ---
    public void AbrirAyudaMezcla()
    {
        // Mostramos el panel de mezcla
        panelAyudaMezcla.SetActive(true);

        // Ocultamos los botones del juego para limpiar la pantalla
        if (botonCambiarKit != null) botonCambiarKit.SetActive(false);
        if (botonAyuda != null) botonAyuda.SetActive(false);
    }

    public void CerrarAyudaMezcla()
    {
        // Ocultamos el panel
        panelAyudaMezcla.SetActive(false);

        // Volvemos a mostrar los botones del juego
        if (botonCambiarKit != null) botonCambiarKit.SetActive(true);
        if (botonAyuda != null) botonAyuda.SetActive(true);
    }

    // --- Función de "Empezar" (Fin del Tutorial) ---
    public void EmpezarAplicacion()
    {
        panelTutorialCompleto.SetActive(false);

        if (botonCambiarKit != null) botonCambiarKit.SetActive(true);
        if (botonAyuda != null) botonAyuda.SetActive(true);
    }

    // --- Navegación del Tutorial (Sin cambios) ---
    public void SiguienteSlide()
    {
        if (slideActual < slides.Length - 1) MostrarSlide(slideActual + 1);
    }

    public void AnteriorSlide()
    {
        if (slideActual > 0) MostrarSlide(slideActual - 1);
    }

    void MostrarSlide(int indice)
    {
        if (slides.Length > 0) slides[slideActual].SetActive(false);
        slides[indice].SetActive(true);
        slideActual = indice;

        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].sprite = (i == slideActual) ? dotActivo : dotInactivo;
        }

        botonAtras.gameObject.SetActive(slideActual > 0);
        botonSiguiente.gameObject.SetActive(slideActual < slides.Length - 1);
        botonEmpezar.gameObject.SetActive(true);
    }
}