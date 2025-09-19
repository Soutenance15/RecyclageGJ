using UnityEngine;

public class StrechingObject : MonoBehaviour
{
    // public Vector3 nextScale = new Vector3(10, 1, 1);
    public float speed = 2;
    private Vector3 vector3Increment = Vector3.one;

    private Vector3 targetScaleUp = new Vector3(5, 1, 1);
    private Vector3 targetScaleDown = Vector3.one;

    private bool tryScaleUp;
    private bool tryScaleDown;

    void Awake()
    {
        // Au départ on cherche à try scale up
        tryScaleUp = true;
    }

    // Update is called once per frame
    void Update()
    {
        // Tant que la scale de l'objet est différents de la target scale, on modifie la scale

        if (tryScaleUp)
        {
            if (targetScaleUp.x >= transform.localScale.x)
            {
                // Vector3 scaleDir = (targetScale - transform.localScale).normalized; // Comme pour le MovingObject on normalie la difference pour garder un mouvement constant
                Vector3 stepscale = vector3Increment * speed * Time.deltaTime; // Ajoute la speed a la direction
                // transform.localScale += stepscale;
                transform.localScale = new Vector3(
                    transform.localScale.x + stepscale.x,
                    transform.localScale.y,
                    transform.localScale.y
                );
            }
            else
            {
                tryScaleUp = false;
                tryScaleDown = true;
                // targetScaleDown = new Vector3(1, 1, 1);
            }
        }
        if (tryScaleDown)
        {
            if (targetScaleDown.x <= transform.localScale.x)
            {
                Vector3 stepscale = vector3Increment * speed * Time.deltaTime; // Ajoute la speed a la direction
                // transform.localScale += stepscale;
                transform.localScale = new Vector3(
                    transform.localScale.x - stepscale.x,
                    transform.localScale.y,
                    transform.localScale.y
                );
            }
            else
            {
                tryScaleDown = false;
                tryScaleUp = true;
                // targetScaleUp = new Vector3(10, 1, 1);
            }
        }
    }
}
