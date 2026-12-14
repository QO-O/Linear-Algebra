// using UnityEngine;

// public class M6Lesson2 : MonoBehaviour
// {
//     [SerializeField] Transform[] points;
//     [SerializeField]  GameObject ball;
//     [SerializeField]  pLine line;
//     [SerializeField]  Matrix3x3 matrix;
//     [SerializeField] GVector[] vectors;
//     [SerializeField] Vector3 velocity = new Vector3(4, 3, 0);
//     Vector2 minScreen, maxScreen;
//     SpriteRenderer ballRenderer;

//     void Start()
//     {
//         minScreen = Camera.main.ScreenToWorldPoint(Vector2.zero);
//         maxScreen = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
//         ballRenderer = ball.GetComponent<SpriteRenderer>();
//     }

//     void Update()
//     {
//         ball.transform.position += velocity * Time.deltaTime;

//         if (ball.transform.position.x < minScreen.x || ball.transform.position.x > maxScreen.x)
//         {
//             velocity.x *= -1;
//         } 
//         if (ball.transform.position.y < minScreen.y || ball.transform.position.y > maxScreen.y)
//         {
//             velocity.y *= -1;
//         }

//         line.supportVector = points[0].position;
//         line.directionVector = points[1].position - points[0].position;

//         matrix = new Matrix3x3(points[0].transform.position.x, points[1].transform.position.x, ball.transform.position.x,
//                                 points[0].transform.position.y, points[1].transform.position.y, ball.transform.position.y,
//                                 1, 1, 1);

//         Debug.Log("Determinant: " + matrix.Determinant());

//         if (matrix.Determinant() > 0)
//         {
//             ballRenderer.color = Color.red;
//         } else if (matrix.Determinant() < 0)
//         {
//             ballRenderer.color = Color.green;
//         }
//         else
//         {
//             ballRenderer.color = Color.white;
//         }
//     }
// }