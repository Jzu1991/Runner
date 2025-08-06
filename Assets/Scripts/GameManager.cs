using UnityEngine;

// Esta es una versión actualizada del GameManager.
// Ahora se comunica con el MenuManager para mostrar la pantalla de Game Over.
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public float score;
    private bool isGameOver = false;
    public int scoreMultiplier = 1;

    // Referencia al MenuManager en la escena.
    private MenuManager menuManager;

    public static event System.Action<int> OnScoreChanged;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Buscamos el MenuManager en la escena para poder comunicarnos con él.
        menuManager = Object.FindFirstObjectByType<MenuManager>();
    }
    
    void Update()
    {
        if (!isGameOver)
        {
            score += Time.deltaTime * scoreMultiplier;
            OnScoreChanged?.Invoke((int)score);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log("Game Over! Puntaje final: " + (int)score);

        // En lugar de reiniciar, llamamos al MenuManager para que muestre la pantalla de derrota.
        if (menuManager != null)
        {
            menuManager.ShowGameOverScreen((int)score);
        }
    }
}
