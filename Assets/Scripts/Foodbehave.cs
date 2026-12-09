using UnityEngine;

public class Foodbehave : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "BottomWall")
        {
            Destroy(gameObject, 5f);
        }
    }
}
