using UnityEngine;
using UnityEngine.UI; // Necesario para trabajar con elementos de UI como Text.

// UIManager se encarga de actualizar todos los elementos de la interfaz de usuario.
public class UIManager : MonoBehaviour
{
    // --- REFERENCIAS DE UI ---
    public Text scoreText; // Referencia al objeto de texto que mostrará el puntaje.

    // El método OnEnable se llama cuando el objeto se activa.
    private void OnEnable()
    {
        // Nos suscribimos al evento OnScoreChanged del GameManager.
        // Cada vez que el GameManager dispare ese evento, se llamará a nuestro método UpdateScoreText.
        GameManager.OnScoreChanged += UpdateScoreText;
    }

    // El método OnDisable se llama cuando el objeto se desactiva.
    private void OnDisable()
    {
        // Es una buena práctica desuscribirse de los eventos para evitar errores.
        GameManager.OnScoreChanged -= UpdateScoreText;
    }

    /// <summary>
    /// Actualiza el texto del puntaje en la pantalla.
    /// </summary>
    /// <param name="newScore">El nuevo puntaje a mostrar.</param>
    private void UpdateScoreText(int newScore)
    {
        if (scoreText != null)
        {
            scoreText.text = "Puntaje: " + newScore.ToString();
        }
    }
}
