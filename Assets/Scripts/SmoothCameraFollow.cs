using UnityEngine;

public class SmoothCameraFollow : MonoBehaviour
{
    public Vector3 offset;
    public float damping;

    public Transform target;

    private Vector3 vel = Vector3.zero;

    public bool zoomOut = false;
    public float zoomSpeed = 5f;
    public float zoomDistance = 3f;

    private float sp = 1f;

    void Start()
    {
        if (zoomOut)
            GetComponent<Camera>().orthographicSize = GetComponent<Camera>().orthographicSize + zoomDistance;
    }
    void ZoomOut()
    {
        //its a cool effect, but...
        GetComponent<Camera>().orthographicSize = Mathf.SmoothDamp(5f, 5f + zoomDistance, ref sp, zoomSpeed, 3f);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 targetPosition = target.position + offset;

        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref vel, damping);
        
    }
}
