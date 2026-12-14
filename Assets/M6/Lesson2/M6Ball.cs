using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class M6Ball : MonoBehaviour
{
    [SerializeField] private ReflectionLine line;
    [SerializeField] private Vector2 boundsMin = new Vector2(-5, -5);
    [SerializeField] private Vector2 boundsMax = new Vector2(5, 5);
    [SerializeField] private float speed = 3f;

    private Vector2 dir;
    private SpriteRenderer sr;
    private float lastSide;

    [SerializeField] private Transform arrowPivot;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        dir = Random.insideUnitCircle.normalized;
        sr.color = Color.green;
        lastSide = Mathf.Sign(line.Side(transform.position));
    }

    void Update()
    {
        transform.position += (Vector3)(dir * speed * Time.deltaTime);

        Bounce();
        CheckLineCrossing();

        if (arrowPivot != null)
        arrowPivot.right = dir;
    }

    private void Bounce()
    {
        Vector2 p = transform.position;
        if (p.x < boundsMin.x) { p.x = boundsMin.x; dir.x = Mathf.Abs(dir.x); }
        if (p.x > boundsMax.x) { p.x = boundsMax.x; dir.x = -Mathf.Abs(dir.x); }
        if (p.y < boundsMin.y) { p.y = boundsMin.y; dir.y = Mathf.Abs(dir.y); }
        if (p.y > boundsMax.y) { p.y = boundsMax.y; dir.y = -Mathf.Abs(dir.y); }
        transform.position = p;
    }

    private void CheckLineCrossing()
    {
        float side = Mathf.Sign(line.Side(transform.position));
        if (side != lastSide && side != 0)
        {
            sr.color = (sr.color == Color.green) ? Color.red : Color.green;
            lastSide = side;
        }
        else if (side != 0)
        {
            lastSide = side;
        }
    }
}