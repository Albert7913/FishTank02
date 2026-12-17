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

    [Header("Food")]
    [SerializeField] private float eatingDistance = 0.5f;
    [SerializeField] private float foodDetectionInterval = 0.5f;

    private Rigidbody2D rb;
    private BoxCollider2D tankBounds;
    private Vector2 targetPoint;

    public int Hungerlevel = 100;

    // Maden fisken leder efter
    private GameObject targetFood;

    // Timer
    private float foodSearchTimer;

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

    private void Update()
    {
        // leder efter mad af og til
        foodSearchTimer += Time.deltaTime;

        if (foodSearchTimer >= foodDetectionInterval)
        {
            foodSearchTimer = 0f;

            FindFood();
        }
    }

    private void FixedUpdate()
    {
        Vector2 currentPosition = rb.position;

        // Hvis maden eksisterer, så er den destinationen
        if (targetFood != null)
        {
            targetPoint = targetFood.transform.position;
        }

        Vector2 direction =
            (targetPoint - currentPosition).normalized;

        float targetAngle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        float smoothAngle = Mathf.LerpAngle(
            rb.rotation,
            targetAngle,
            turnSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(smoothAngle);

        rb.linearVelocity = transform.right * swimSpeed;

        float distance =
            Vector2.Distance(currentPosition, targetPoint);

        // If the fish is targeting food
        if (targetFood != null)
        {
            if (distance <= eatingDistance)
            {
                EatFood();
            }
        }
        else
        {
            // Normal wandering behaviour
            if (distance <= arrivalDistance)
            {
                ChooseNewTarget();
            }
        }
    }

    // Find the closest food object
    private void FindFood()
    {
        // Don't search if already chasing food
        if (targetFood != null)
        {
            return;
        }

        GameObject[] foodObjects =
            GameObject.FindGameObjectsWithTag("Food");

        float closestDistance = Mathf.Infinity;

        GameObject closestFood = null;

        foreach (GameObject food in foodObjects)
        {
            float distance = Vector2.Distance(
                transform.position,
                food.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;

                closestFood = food;
            }
        }

        // Set the closest food as the target
        if (closestFood != null)
        {
            targetFood = closestFood;
        }
    }

    // Eat the food when close enough
    private void EatFood()
    {
        if (targetFood == null)
        {
            return;
        }

        // Remove food from the scene
        Destroy(targetFood);

        targetFood = null;

        // Increase hunger level
        Hungerlevel = Mathf.Min(Hungerlevel + 20, 100);

        // Return to wandering
        ChooseNewTarget();
    }

    private void ChooseNewTarget()
    {
        Bounds bounds = tankBounds.bounds;

        float minX = bounds.min.x + wallOffset;
        float maxX = bounds.max.x - wallOffset;
        float minY = bounds.min.y + wallOffset;
        float maxY = bounds.max.y - wallOffset;

        // undgå invalid ranges
        if (minX > maxX || minY > maxY)
        {
            targetPoint = bounds.center;
            return;
        }

        targetPoint = new Vector2(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY)
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // hvis maden ikke eksisterer så vælg nyt target
        if (targetFood == null)
        {
            ChooseNewTarget();
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Red = mad
        // Green = normal 

        if (targetFood != null)
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.green;
        }

        Gizmos.DrawSphere(targetPoint, 0.15f);

        Gizmos.DrawLine(
            transform.position,
            targetPoint
        );
    }
}