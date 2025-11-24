using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("--- PARTE 1: ¿DÓNDE SUENA? (Audio Sources) ---")]
    // Arrastra aquí los objetos que tienen el componente AudioSource en tus ImageTargets
    public AudioSource reproductorBateria;
    public AudioSource reproductorGuitarra; 
    public AudioSource reproductorPiano;
    public AudioSource reproductorCoro; // Este es para tu Voz_ImgT

    [Header("--- PARTE 2: ¿QUÉ SUENA? (Tus Kits) ---")]
    // Aquí pondremos los archivos de audio.
    // Elemento 0 = Kit 1
    // Elemento 1 = Kit 2
    public AudioClip[] clipsBateria;
    public AudioClip[] clipsGuitarra;
    public AudioClip[] clipsPiano;
    public AudioClip[] clipsCoro;

    // Un contador interno para saber cual kit está sonando (0, 1, etc.)
    private int kitActual = 0;

    public void CambiarSiguienteKit()
    {
        // 1. Aumentamos el índice para pasar al siguiente género
        kitActual++;

        // 2. Si nos pasamos del total de kits, volvemos al principio (loop)
        // Usamos clipsBateria.Length como referencia para saber cuántos kits hay
        if (kitActual >= clipsBateria.Length)
        {
            kitActual = 0;
        }

        // 3. Asignamos los nuevos clips a los reproductores (Solo si existen)
        if (clipsBateria.Length > kitActual) reproductorBateria.clip = clipsBateria[kitActual];
        if (clipsGuitarra.Length > kitActual) reproductorGuitarra.clip = clipsGuitarra[kitActual];
        if (clipsPiano.Length > kitActual) reproductorPiano.clip = clipsPiano[kitActual];
        if (clipsCoro.Length > kitActual) reproductorCoro.clip = clipsCoro[kitActual];

        // 4. REINICIAR AUDIO
        // Si el instrumento estaba sonando, le damos Play de nuevo para 
        // que el cambio se note al instante
        if (reproductorBateria.isPlaying) reproductorBateria.Play();
        if (reproductorGuitarra.isPlaying) reproductorGuitarra.Play();
        if (reproductorPiano.isPlaying) reproductorPiano.Play();
        if (reproductorCoro.isPlaying) reproductorCoro.Play();

        Debug.Log("¡Cambiado al Kit número: " + (kitActual + 1) + "!");
    }
}