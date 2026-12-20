using UnityEngine;

public class AlgaeRemoval : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.GetComponent<Algerenser>() != null)
        {
                      Destroy(gameObject);
        }
    }
}
//kodeforfatter: Michelle Doran