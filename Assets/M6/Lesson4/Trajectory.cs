using UnityEngine;

public class Trajectory : MonoBehaviour
{
    [SerializeField] private Transform sun;
    [SerializeField] private float radius = 3f;
    [SerializeField] private float angularSpeed = 90f;
    [SerializeField] private float angle = 0f;

    void Update()
    {
        angle += angularSpeed * Time.deltaTime;

        float rad = angle * Mathf.Deg2Rad;
        Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;
        transform.position = (Vector2)sun.position + offset;

        Vector2 tangent = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad)) * Mathf.Deg2Rad * angularSpeed;
        transform.up = tangent;
    }
}