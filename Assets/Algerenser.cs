using UnityEngine;
using UnityEngine.InputSystem;
public class Algerenser : MonoBehaviour

{
// I Inspector tilknyttes akvariets fire vægge.
        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SerializeField.html
        [SerializeField] private SpriteRenderer Left_wall;
        [SerializeField] private SpriteRenderer Right_wall;
        [SerializeField] private SpriteRenderer Bund_wall;
        [SerializeField] private SpriteRenderer Top_wall;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Camera mainCamera;
    private BoxCollider2D clickArea;
    private bool isDragging = false;
    private Vector3 dragOffset;
    private SpriteRenderer cleanerRenderer;

void Start()
{
    // Find scenens hovedkamera og renserens klikområde.
    mainCamera = Camera.main;
    clickArea = GetComponent<BoxCollider2D>();
    cleanerRenderer = GetComponent<SpriteRenderer>();
}

void Update()
{
    // Gør intet, hvis der ikke er en mus.
    if (Mouse.current == null)
    {
        return;
    }

    // Læs musens position på skærmen.
    Vector2 mouseScreenPosition = Mouse.current.position.ReadValue();

    // Find renserens dybde set fra kameraet.
    float depth = mainCamera.WorldToScreenPoint(transform.position).z;

    // Omregn skærmpositionen til en position i spillets verden.
    // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Camera.ScreenToWorldPoint.html
    Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(
        new Vector3(mouseScreenPosition.x, mouseScreenPosition.y, depth)
    );

    // Behold renserens oprindelige Z-position.
    mouseWorldPosition.z = transform.position.z;

    // Start kun trækket, hvis klikket rammer renseren.
    // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Collider2D.OverlapPoint.html
    if (Mouse.current.leftButton.wasPressedThisFrame
        && clickArea.OverlapPoint(mouseWorldPosition))
    {
        isDragging = true;
        dragOffset = transform.position - mouseWorldPosition;
    }

    // Stop trækket, når museknappen slippes.
    if (!Mouse.current.leftButton.isPressed)
    {
        isDragging = false;
    }

    if (isDragging)
    {
    Vector3 targetPosition = mouseWorldPosition + dragOffset;
// https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Bounds-extents.html
    float halfWidth = cleanerRenderer.bounds.extents.x;
    float halfHeight = cleanerRenderer.bounds.extents.y;

    // Brug væggenes indvendige kanter.
    // Giv plads til hele renseren inden for væggene.
    // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Renderer-bounds.html
    float minX = Left_wall.bounds.max.x + halfWidth;
    float maxX = Right_wall.bounds.min.x - halfWidth;
    float minY = Bund_wall.bounds.max.y + halfHeight;
    float maxY = Top_wall.bounds.min.y - halfHeight;

    // Hold positionen mellem de beregnede grænser.
    // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Mathf.Clamp.html
    targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
    targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

    // Flyt renseren til den begrænsede position.
    transform.position = targetPosition;
}
}
}