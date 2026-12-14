using UnityEngine;

public class Midpoint : MonoBehaviour
{
    [SerializeField] Transform end1;
    [SerializeField] Transform end2;

    void LateUpdate() 
    {
        transform.position = (end1.position + end2.position) / 2f;
    }
}