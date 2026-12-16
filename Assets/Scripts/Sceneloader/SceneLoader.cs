
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneToLoad;
    GameObject[] enemies;

    public void Start()
    {
        enemies = GameObject.FindGameObjectsWithTag("Enemy");

    }

    public void LoadScene()
    {

        foreach(GameObject enemy in enemies)
        {
            enemy.SetActive(true);
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneToLoad);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

