using UnityEngine;

public class Triangle : MonoBehaviour
{
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;

    [SerializeField] LineRenderer lr;

    void Start()
    {
        
    }

    void Update()
    {
    {
        lr.useWorldSpace = true;
        lr.SetPosition(0, pointA.position);
        lr.SetPosition(1, pointB.position);
    }
    }
}
