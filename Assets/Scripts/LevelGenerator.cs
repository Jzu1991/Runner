using System.Collections.Generic;
using UnityEngine;

// Este script genera el nivel de forma procedural, creando y eliminando secciones a medida que el jugador avanza.
public class LevelGenerator : MonoBehaviour
{
    // --- VARIABLES DE GENERACIÓN DE NIVEL ---
    public GameObject[] levelSections; // Array con los prefabs de las secciones del nivel.
    public float sectionLength = 50f; // La longitud de cada sección del nivel.
    public int numberOfSectionsOnScreen = 3; // Cuántas secciones se mantienen activas a la vez.
    public Transform playerTransform; // Referencia a la posición del jugador.

    private List<GameObject> activeSections = new List<GameObject>();
    private float spawnPosition = 0f; // Posición en Z donde se generará la siguiente sección.

    void Start()
    {
        // Generamos las primeras secciones del nivel al iniciar.
        for (int i = 0; i < numberOfSectionsOnScreen; i++)
        {
            SpawnSection(Random.Range(0, levelSections.Length));
        }
    }

    void Update()
    {
        // Si el jugador ha avanzado lo suficiente, generamos una nueva sección y eliminamos la más antigua.
        if (playerTransform.position.z - sectionLength > spawnPosition - (numberOfSectionsOnScreen * sectionLength))
        {
            SpawnSection(Random.Range(0, levelSections.Length));
            DeleteOldestSection();
        }
    }

    // --- MÉTODOS DE GENERACIÓN ---

    /// <summary>
    /// Genera una nueva sección del nivel en la posición correspondiente.
    /// </summary>
    /// <param name="sectionIndex">El índice del prefab de la sección a generar.</param>
    private void SpawnSection(int sectionIndex)
    {
        // Instanciamos la sección y la añadimos a nuestra lista de secciones activas.
        GameObject newSection = Instantiate(levelSections[sectionIndex], transform.forward * spawnPosition, transform.rotation);
        activeSections.Add(newSection);
        spawnPosition += sectionLength; // Actualizamos la posición para la siguiente sección.
    }

    /// <summary>
    /// Elimina la sección más antigua que ha quedado detrás del jugador.
    /// </summary>
    private void DeleteOldestSection()
    {
        Destroy(activeSections[0]);
        activeSections.RemoveAt(0);
    }
}
