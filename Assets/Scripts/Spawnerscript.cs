using UnityEngine;
using UnityEngine.InputSystem;

//Albert
//https://www.youtube.com/watch?v=aBzpvUXibw0
public class SpawnerScript : MonoBehaviour 
{
    public GameObject foodPrefab;   
    private Vector2 randomPosition;
    public GameObject Right_Wall;
    public GameObject Left_Wall;
    public GameObject Top_Wall;
    public GameObject Bund_Wall;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SpawnFood();
        }
    }

    private void SpawnFood()
    {
        randomPosition = new Vector2(
            Random.Range(Left_Wall.transform.position.x + 1f, Right_Wall.transform.position.x - 1f),
            Random.Range(Bund_Wall.transform.position.y + 1f, Top_Wall.transform.position.y - 1f));

        Instantiate(foodPrefab, randomPosition, Quaternion.identity);
    }
}

