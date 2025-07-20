using ITHappy;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    Camera camera;
    [Header("Camera Zoom")]
    [SerializeField] float minScrollSize;
    [SerializeField] float maxScrollSize;
    [SerializeField] float scrollSpeed;

    public float dragSpeed = 2.0f;
    private Vector3 lastInputPosition;
   
    private bool isDragging = false;
    private void Awake()
    {
        camera = GetComponent<Camera>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            camera.orthographicSize -= scroll * scrollSpeed;
            camera.orthographicSize = Mathf.Clamp(camera.orthographicSize, minScrollSize, maxScrollSize);
        }

        //MOUSE DRAG
        // === MOUSE ===
        if (Input.GetMouseButtonDown(0))
        {
            lastInputPosition = Input.mousePosition;
            isDragging = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        // === TOUCH ===
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                lastInputPosition = touch.position;
                isDragging = true;
            }
            else if (touch.phase == TouchPhase.Moved && isDragging)
            {
                DragCamera(touch.position);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isDragging = false;
            }
        }

        // Mouse ile sürükleme
        if (isDragging && Input.GetMouseButton(0))
        {
            DragCamera(Input.mousePosition);
        }
    }
    void DragCamera(Vector3 currentInputPosition)
    {
        Vector3 delta = currentInputPosition - lastInputPosition;

        // Kameranýn sað ve ileri yönlerini al
        Vector3 right = camera.transform.right;
        Vector3 forward = Vector3.Cross(right, Vector3.up); // Yere paralel ileri yön

        // Kamerayý delta'ya göre hareket ettir
        Vector3 move = (-right * delta.x - forward * delta.y) * dragSpeed * Time.deltaTime;

        camera.transform.position += move;
        lastInputPosition = currentInputPosition;
    }
}
