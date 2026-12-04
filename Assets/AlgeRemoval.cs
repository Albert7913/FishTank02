using UnityEngine;

public class AlgaeRemoval : MonoBehaviour
{
    // Unity kalder metoden, når en anden collider kommer ind i triggeren.
    // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MonoBehaviour.OnTriggerEnter2D.html
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kontrollér, om det andet objekt har Algerenser-scriptet.
        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Component.GetComponent.html
        if (other.GetComponent<Algerenser>() != null)
        {
            // Fjern denne algeprik fra scenen.
            // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Object.Destroy.html
            Destroy(gameObject);
        }
    }
}
