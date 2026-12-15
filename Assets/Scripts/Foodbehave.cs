using UnityEngine;


public class Foodbehave : MonoBehaviour
{
    public int foodvalue = 10;

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Bund_Wall"))
        {
            Destroy(gameObject, 5f);
        }

        else if (collision.gameObject.CompareTag("Fish")) 
        {
            
             Destroy(gameObject); 
            
        }
    }

    
}