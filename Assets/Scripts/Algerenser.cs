using UnityEngine;
using UnityEngine.InputSystem;
public class Algerenser : MonoBehaviour

{
        [SerializeField] private SpriteRenderer Left_wall;
        [SerializeField] private SpriteRenderer Right_wall;
        [SerializeField] private SpriteRenderer Bund_wall;
        [SerializeField] private SpriteRenderer Top_wall;

    private Camera mainCamera;
    private BoxCollider2D clickArea;
    private bool isDragging = false;
    private Vector3 dragOffset;
    private SpriteRenderer cleanerRenderer;

    void Start()
    {
        mainCamera = Camera.main;
        clickArea = GetComponent<BoxCollider2D>();
        cleanerRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Mouse.current == null)
     {
           return;
     }

    Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

    float depth = mainCamera.WorldToScreenPoint(transform.position).z;

    Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
        new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, depth)
    );

    mouseWorldPosition.z = transform.position.z;

    if (Mouse.current.leftButton.wasPressedThisFrame
        && clickArea.OverlapPoint(mouseWorldPosition))
    {
        isDragging = true;
        dragOffset = transform.position - mouseWorldPosition;
    }

     if (!Mouse.current.leftButton.isPressed)
    {
        isDragging = false;
    }

    if (isDragging)
    {
        Vector3 targetPosition = mouseWorldPosition + dragOffset;

        float halfWidth = cleanerRenderer.bounds.extents.x;
        float halfHeight = cleanerRenderer.bounds.extents.y;

        float minX = Left_wall.bounds.max.x + halfWidth;
        float maxX = Right_wall.bounds.min.x - halfWidth;
        float minY = Bund_wall.bounds.max.y + halfHeight;
        float maxY = Top_wall.bounds.min.y - halfHeight;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

        transform.position = targetPosition;
    }
    }
}
//kodeforfatter: Michelle Doran