using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private Transform origin;
    [SerializeField] private Transform directionSource;
    [SerializeField] private LineRenderer line;
    [SerializeField] private float length = 1.5f;

    void Update()
    {
        Vector2 dir = directionSource.right;
        line.positionCount = 2;
        line.SetPosition(0, origin.position);
        line.SetPosition(1, (Vector2)origin.position + dir * length);
    }
}