using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public Button buttonLevel1;
    public Button buttonLevel2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        buttonLevel1.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Level1");
        });

        buttonLevel2.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Level2");
        });
    }
}
