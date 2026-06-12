using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.position =
            startPos +
            new Vector3(
                Mathf.Sin(Time.time * speed) * 3f,
                0,
                0
            );
    }
}