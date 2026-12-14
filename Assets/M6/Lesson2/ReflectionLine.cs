using UnityEngine;

public class ReflectionLine : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private LineRenderer line;

    void Update()
    {
        Vector2 dir = ((Vector2)pointB.position - (Vector2)pointA.position).normalized;

        float L = 100f;
        line.positionCount = 2;
        line.SetPosition(0, (Vector2)pointA.position - dir * L);
        line.SetPosition(1, (Vector2)pointB.position + dir * L);
    }

    public float Side(Vector2 p)
    {
        Matrix3x3 m = new Matrix3x3(
            pointA.position.x, pointB.position.x, p.x,
            pointA.position.y, pointB.position.y, p.y,
            1, 1, 1);
        return m.Determinant();
    }
}