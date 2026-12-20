using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TankArea : MonoBehaviour
{
    public BoxCollider2D Bounds { get; private set; }

    private void Awake()
    {
        Bounds = GetComponent<BoxCollider2D>();
    }
}
//Kode: Bjørn BF