using UnityEngine;
//albert
public class Foodbehave : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Bund_Wall")
        {
            Destroy(gameObject, 5f);
        }
    }
}
