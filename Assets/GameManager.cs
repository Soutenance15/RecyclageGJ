using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance; // Singleton

    public GameObject spawnGarbage;
    public GameObject garbagePrefab;

    public GameObject dialogLevel;

    void Awake()
    {

        if (garbagePrefab == null)
        {
            garbagePrefab = GameObject.Find("Garbage");
            spawnGarbage = GameObject.Find("SpawnGarbage");
        }

        Time.timeScale = 1; // Play la game, si c'était en pause, ca relance le temps
        if (dialogLevel != null)
        {
            dialogLevel.SetActive(false);
        }
        // Singleton: une seule instance persiste entre les scènes
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GarbageWasDestroyed()
    {
        Instantiate(garbagePrefab, spawnGarbage.transform.position, Quaternion.identity);
    }

    public void LevelSuccess()
    {
        Time.timeScale = 0; // pause la game
        dialogLevel.SetActive(true);
    }
}
