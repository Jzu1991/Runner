using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar escenas
using UnityEngine.UI; // Necesario para el texto

// Gestiona toda la interfaz de usuario, incluyendo el menú principal y la pantalla de Game Over.
public class MenuManager : MonoBehaviour
{
    // --- REFERENCIAS A PANELES DE UI ---
    [Header("Paneles de UI")]
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;
    public GameObject inGameUIPanel; // El panel que muestra el puntaje durante el juego

    // --- REFERENCIAS A TEXTOS ---
    [Header("Textos")]
    public Text finalScoreText;
    public Text inGameScoreText;

    private void Start()
    {
        // Al empezar, si estamos en la escena del menú, mostramos el menú principal.
        // Si estamos en la escena de juego, mostramos la UI del juego.
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            ShowMainMenu();
        }
        else
        {
            ShowInGameUI();
        }
    }

    // --- MÉTODOS PARA MOSTRAR/OCULTAR PANELES ---

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        gameOverPanel.SetActive(false);
        inGameUIPanel.SetActive(false);
    }

    public void ShowGameOverScreen(int finalScore)
    {
        mainMenuPanel.SetActive(false);
        gameOverPanel.SetActive(true);
        inGameUIPanel.SetActive(false);
        finalScoreText.text = "Puntaje Final: " + finalScore;
    }

    public void ShowInGameUI()
    {
        mainMenuPanel.SetActive(false);
        gameOverPanel.SetActive(false);
        inGameUIPanel.SetActive(true);
    }

    // --- FUNCIONALIDAD DE BOTONES ---

    /// <summary>
    /// Carga la escena principal del juego. Se asigna al botón "Jugar".
    /// </summary>
    public void StartGame()
    {
        // Asegúrate de que tu escena de juego se llame "GameScene" o cámbialo aquí.
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// Recarga la escena actual del juego. Se asigna al botón "Reintentar".
    /// </summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Carga la escena del menú principal. Se asigna al botón "Menú".
    /// </summary>
    public void GoToMenu()
    {
        // Asegúrate de que tu escena de menú se llame "MainMenu" o cámbialo aquí.
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>
    /// Cierra la aplicación. Se asigna al botón "Salir".
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
