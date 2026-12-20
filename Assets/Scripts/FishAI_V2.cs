using UnityEngine;
//Tidlig version af fishAI, ikke anvendt i det endelige projekt
public class FishAIv2 : MonoBehaviour
{
    [SerializeField] private BoxCollider2D tankBounds;
    
    [Header("Movement")]
    public float swimSpeed = 2f;
    public float turnSpeed = 3f;

    [Header("Tank Bounds")]
    public float minX = -7f;
    public float maxX = 7f;
    public float minY = -4f;
    public float maxY = 4f;

    [Header("Behaviour")]
    public float arrivalDistance = 0.5f;

    private Rigidbody2D rb;
    private Vector2 targetPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ChooseNewTarget();
    }

    void FixedUpdate()
    {
        Vector2 position = rb.position;

        Vector2 direction =
            (targetPoint - position).normalized;

        // Rotation
        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float angle = Mathf.LerpAngle(
            rb.rotation,
            targetAngle,
            turnSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(angle);

        // Bevægelse
        rb.linearVelocity = transform.right * swimSpeed;

        // Tæt nok på target?
        if (Vector2.Distance(position, targetPoint) < arrivalDistance)
        {
            ChooseNewTarget();
        }
    }

    void ChooseNewTarget()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Hvis obj rammer væggen vælger ny destination.
        ChooseNewTarget();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(targetPoint, 0.2f);
    }
}
//Kode: Bjørn BF