using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FishAIv3 : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float swimSpeed = 2f;
    [SerializeField] private float turnSpeed = 3f;

    [Header("Behaviour")]
    [SerializeField] private float arrivalDistance = 0.5f;
    [SerializeField] private float wallOffset = 0.5f;

    private Rigidbody2D rb;
    private BoxCollider2D tankBounds;
    private Vector2 targetPoint;

    public int Hungerlevel = 100;

    public Vector2 FoodprefabPosition { get; private set; }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        TankArea tank = FindAnyObjectByType<TankArea>();
        if (tank == null)
        {
            Debug.LogError("No TankArea found!");
            enabled = false;
            return;
        }

        tankBounds = tank.Bounds;

        ChooseNewTarget();
    }

    private void FixedUpdate()
    {
        Vector2 currentPosition = rb.position;

        Vector2 direction =
            (targetPoint - currentPosition).normalized;

        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float smoothAngle = Mathf.LerpAngle(
            rb.rotation,
            targetAngle,
            turnSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(smoothAngle);

        rb.linearVelocity = transform.right * swimSpeed;

        if (Vector2.Distance(currentPosition, targetPoint)
            <= arrivalDistance)
        {
            ChooseNewTarget();
        }
    }

    private void ChooseNewTarget()
    {
        Bounds bounds = tankBounds.bounds;

        targetPoint = new Vector2(
            Random.Range(
                bounds.min.x + wallOffset,
                bounds.max.x - wallOffset),

            Random.Range(
                bounds.min.y + wallOffset,
                bounds.max.y - wallOffset)
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ChooseNewTarget();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(targetPoint, 0.15f);
    }


    //tanken her var at finde  det food der de spawnet ind i fishtank

}