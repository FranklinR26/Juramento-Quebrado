using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Configuración de nivel")]
    public string nextSceneName = "Nivel2";

    private int enemiesAlive;

    void Start()
    {
        enemiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;
        Debug.Log("Enemigos detectados al inicio: " + enemiesAlive);
    }

public void EnemyDefeated(string enemyName)
{
    enemiesAlive--;
    Debug.Log($"{enemyName} fue derrotado. Restan: {enemiesAlive}");

    if (enemiesAlive <= 0)
    {
        Debug.Log("¡Todos los fantasmas fueron eliminados!");
        Invoke(nameof(LoadNextScene), 2f);
    }
}


    void LoadNextScene()
    {
        if (Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("⚠️ La escena '" + nextSceneName + "' no está en Build Settings. Agrégala para que funcione.");
        }
    }
}
