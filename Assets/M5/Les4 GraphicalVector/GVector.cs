using Unity.VisualScripting;
using UnityEngine;

public class GVector : MonoBehaviour
{
    [SerializeField] LineRenderer lr;
    [SerializeField] Transform arrow;

    public Vector3 vector = new Vector3 (2, 3, 0);
    void Start()
    {
        
    }

    void Update()
    {
        lr.SetPosition(0, Vector3.zero);
        lr.SetPosition(1, new Vector3(vector.magnitude, 0, 0));

        arrow.localPosition = new Vector3(vector.magnitude, 0, 0);

        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg);
    }
}
