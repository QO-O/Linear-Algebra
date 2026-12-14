using UnityEngine;

public class Ball : MonoBehaviour
{
    public Vector2 velocity = new Vector2(4f, 2f);

    void Update()
{
    transform.position += (Vector3)(velocity * Time.deltaTime);

    Vector3 position = transform.position;

    if (position.x <= -8f || position.x >= 8f)
    {
        ReflectX();
    }

    if (position.y <= -4f || position.y >= 4f)
    {
        ReflectY();
    }
}

    void ReflectX()
    {

        float newX = -1 * velocity.x + 0 * velocity.y;
        float newY =  0 * velocity.x + 1 * velocity.y;

        velocity = new Vector2(newX, newY);
    }

    void ReflectY()
    {

        float newX = 1 * velocity.x +  0 * velocity.y;
        float newY = 0 * velocity.x + -1 * velocity.y;

        velocity = new Vector2(newX, newY);
    }
}