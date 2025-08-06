using UnityEngine;

// Este script se encarga de generar obstáculos en puntos de aparición específicos dentro de una sección de nivel.
// Debe ser añadido a cada prefab de "Sección de Nivel".
public class ObstacleSpawner : MonoBehaviour
{
    // --- VARIABLES DE APARICIÓN ---
    public GameObject[] obstaclePrefabs; // Array de prefabs de obstáculos para generar.
    public Transform[] spawnPoints; // Puntos exactos donde pueden aparecer los obstáculos.

    [Tooltip("La probabilidad (de 0 a 1) de que un obstáculo aparezca en un punto de aparición.")]
    [Range(0, 1)]
    public float spawnChance = 0.7f; // Probabilidad de que un obstáculo aparezca en un punto.

    void Start()
    {
        // Al iniciar (cuando la sección del nivel es creada), llamamos a la función para generar los obstáculos.
        SpawnObstacles();
    }

    /// <summary>
    /// Recorre todos los puntos de aparición y decide si generar un obstáculo en cada uno.
    /// </summary>
    void SpawnObstacles()
    {
        // Recorremos cada uno de los puntos de aparición que definimos.
        foreach (Transform point in spawnPoints)
        {
            // Tiramos un "dado" virtual. Si el resultado es menor que la probabilidad, generamos un obstáculo.
            if (Random.value < spawnChance)
            {
                // Elegimos un obstáculo aleatorio de nuestro array de prefabs.
                int randomObstacleIndex = Random.Range(0, obstaclePrefabs.Length);
                GameObject obstacle = Instantiate(obstaclePrefabs[randomObstacleIndex], point.position, point.rotation);

                // Hacemos que el obstáculo sea hijo de la sección del nivel.
                // Esto es MUY importante para que se elimine junto con la sección cuando quede atrás.
                obstacle.transform.parent = transform;
            }
        }
    }
}
