using UnityEngine;
using UnityEngine.InputSystem.XR;

public class triggerCamFollow : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public SmoothCameraFollow obj;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            obj.enabled = true;
        }
    }
}
