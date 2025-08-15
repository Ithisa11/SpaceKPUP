using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float moveSpeed = 10f; 
    private Vector3 dragOffset;
    private Camera cam;
    private bool isDragging = false;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        float moveInput = 0;
        if (Input.GetKey(KeyCode.A)) moveInput = -1;
        if (Input.GetKey(KeyCode.D)) moveInput = 1;

        transform.Translate(Vector2.right * moveInput * moveSpeed * Time.deltaTime);
    }

    void OnMouseDown()
    {
        isDragging = true;
        dragOffset = transform.position - GetMouseWorldPos();
    }

    void OnMouseUp()
    {
        isDragging = false;
    }

    void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 mousePos = GetMouseWorldPos() + dragOffset;
            transform.position = new Vector3(mousePos.x, transform.position.y, transform.position.z);
        }
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = Mathf.Abs(cam.transform.position.z);
        return cam.ScreenToWorldPoint(mousePoint);
    }
}
