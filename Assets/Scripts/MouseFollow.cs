using UnityEngine;

public class MouseFollow : MonoBehaviour
{
    private Camera targetCamera;
    [SerializeField] private float fixedY = 0f;
    private float fixedZ = 0f;

    private void Awake()
    {
            targetCamera = Camera.main;
    }

    private void Update()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;

        // For a 2D orthographic camera, the object's Z distance is usually 0.
        mouseScreenPosition.z = Mathf.Abs(targetCamera.transform.position.z);

        Vector3 mouseWorldPosition =
            targetCamera.ScreenToWorldPoint(mouseScreenPosition);

        transform.position = new Vector3(
            mouseWorldPosition.x,
            fixedY,
            fixedZ
        );
    }
}