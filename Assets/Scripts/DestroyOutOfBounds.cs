using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    public float bound;

    void Update()
    {
        if (transform.position.x > bound)
        {
            Destroy(gameObject);
        }
    }
}
