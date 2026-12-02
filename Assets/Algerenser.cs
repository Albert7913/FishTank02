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

void Start()
{
    // Find scenens hovedkamera og renserens klikområde.
    mainCamera = Camera.main;
    clickArea = GetComponent<BoxCollider2D>();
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

    // Flyt renseren, mens vi trækker den.
    if (isDragging)
    {
        transform.position = mouseWorldPosition + dragOffset;
    }
}
}