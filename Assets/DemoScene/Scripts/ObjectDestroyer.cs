using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Garbage"))
        {
            Destroy(collision.gameObject);
            GameManager.Instance.LevelSuccess();
        }
    }
}
