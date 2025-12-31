using UnityEngine;
using UnityEngine.InputSystem;

public class BoxController : MonoBehaviour
{
    public float speed;
    
    void Start()
    {
        
    }

    void Update()
    {
        MoveBox();
    }

    void MoveBox()
    {
        if (Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed);
        }

        if (Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector3.back * Time.deltaTime * speed);
        }
    }

}
