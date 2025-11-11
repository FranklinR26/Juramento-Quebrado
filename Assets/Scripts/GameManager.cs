using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Configuración de nivel")]
    [Tooltip("Nombre de la escena que se cargará cuando todos los fantasmas mueran")]
    public string nextSceneName = "Nivel2"; // Cambia este nombre al de tu siguiente escena

    private int enemiesAlive;

    void Start()
    {
        // Contar cuántos enemigos hay en la escena
        enemiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;
        Debug.Log("Enemigos detectados al inicio: " + enemiesAlive);
    }

    public void EnemyDefeated()
    {
        enemiesAlive--;
        Debug.Log("Un fantasma fue derrotado. Restan: " + enemiesAlive);

        // Si ya no quedan enemigos, cambiar de escena después de 2 segundos
        if (enemiesAlive <= 0)
        {
            Debug.Log("¡Todos los fantasmas fueron eliminados!");
            Invoke("LoadNextScene", 2f);
        }
    }

    void LoadNextScene()
    {
        // Verificar que la escena exista antes de cargarla
        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("⚠️ La escena '" + nextSceneName + "' no está en Build Settings.");
        }
    }
}
