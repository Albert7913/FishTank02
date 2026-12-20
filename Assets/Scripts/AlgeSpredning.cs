using UnityEngine;
using System.Collections;

public class AlgeSpredning : MonoBehaviour
{

    [SerializeField] private GameObject algePrik;

    [SerializeField] private SpriteRenderer Left_wall;
    [SerializeField] private SpriteRenderer Right_wall;
    [SerializeField] private SpriteRenderer Bund_wall;
    [SerializeField] private SpriteRenderer Top_wall;

    IEnumerator Start()
    {
        Vector2 centrum = new Vector2(
            Random.Range(Left_wall.bounds.max.x, Right_wall.bounds.min.x),
            Random.Range(Bund_wall.bounds.max.y, Top_wall.bounds.min.y)
        );

        while (true)
        {
            centrum = centrum + Random.insideUnitCircle * 2f;

            centrum.x = Mathf.Clamp(
                centrum.x,
                Left_wall.bounds.max.x,
                Right_wall.bounds.min.x
            );

            centrum.y = Mathf.Clamp(
                centrum.y,
                Bund_wall.bounds.max.y,
                Top_wall.bounds.min.y
            );

            float radius = Random.Range(1f, 3f);

            for (int antal = 0; antal < 20; antal++)
            {
                Vector2 punkt = centrum + Random.insideUnitCircle * radius;

                GameObject nyPrik = Instantiate(
                    algePrik,
                    new Vector3(punkt.x, punkt.y, 0f),
                    Quaternion.identity
                );

                Bounds prikKanter = nyPrik.GetComponent<SpriteRenderer>().bounds;

                if (prikKanter.min.x < Left_wall.bounds.max.x ||
                    prikKanter.max.x > Right_wall.bounds.min.x ||
                    prikKanter.min.y < Bund_wall.bounds.max.y ||
                    prikKanter.max.y > Top_wall.bounds.min.y)
                {
                    Destroy(nyPrik);
                }

                yield return new WaitForSeconds(0.2f);
            }
        }
    }
}
//kodeforfatter: Michelle Doran