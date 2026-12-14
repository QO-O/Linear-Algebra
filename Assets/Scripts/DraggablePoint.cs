//           using UnityEngine;
// using UnityEngine.InputSystem;

// public class DraggablePoint : MonoBehaviour
// {
//     [SerializeField] InputActionReference pointAction;
//     [SerializeField] InputActionReference pressAction;
//     private bool isDragging = false;
//     void Start()
//     {

//     }

//     private void OnEnable()
//     {
//         pointAction.action.Enable();
//         pressAction.action.Enable();

//         pressAction.action.started += OnPress;
//         pressAction.action.canceled += OnRelease;

//     }

//     private void OnDisable()
//     {
//         pressAction.action.started -= OnPress;
//         pressAction.action.canceled -= OnRelease;

//         pointAction.action.Disable();
//         pressAction.action.Disable();
//     }

//     void Update()
//     {
//         if (!isDragging)
//         {
//             return;
//         }

//         Vector3 screenPos = pointAction.action.ReadValue<Vector2>();
//         Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(
//         screenPos.x, screenPos.y, -Camera.main.transform.position.z));
//         worldPos.z = 0;
//         transform.position = worldPos;

//     }

//     private void OnPress(InputAction.CallbackContext context)
//     {
//         Vector2 screenPos = pointAction.action.ReadValue<Vector2>();
//         float distance = -Camera.main.transform.position.z;
//         Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, distance));

//         Collider2D hit = Physics2D.OverlapPoint(world);
//         if (hit != null && hit.gameObject == gameObject)
//         {
//             isDragging = true;
//         }
//     }

//     private void OnRelease(InputAction.CallbackContext context)
//     {
//         isDragging = false;
//     }
// }
           