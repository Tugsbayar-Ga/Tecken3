// using UnityEngine;

// public class Zoom : MonoBehaviour
// {
//     public bool enableZoom = true;
//     public bool holdToZoom = false;
//     public KeyCode zoomKey = KeyCode.Mouse1;
//     public float zoomFOV = 30.1f;
//     public float fov = 60f;
//     public float zoomStepTime = 5f;

//     private Camera playerCamera;
//     private bool isZoomed = false;
//     private PlayerMovement playerMovement;


//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
//         playerCamera = GetComponent<Camera>();
//         playerCamera.fieldOfView = fov;
//         playerMovement = GetComponentInParent<PlayerMovement>();
//     }

//     // Update is called once per frame
//     void Update()
//     {
//         if (!enableZoom) return;

//         HandleZoom();
//     }

//     void HandleZoom()
//     {
//         bool isSprinting = playerMovement.state == PlayerMovement.MovementState.sprinting;

//         // Cancel and disable zoom while sprinting
//         if (isSprinting)
//         {
//             isZoomed = false;
//             playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, fov, zoomStepTime * Time.deltaTime);
//             return;
//         }

//         // Toggle zoom (press once to zoom, press again to unzoom)
//         if (!holdToZoom)
//         {
//             if (Input.GetKeyDown(zoomKey))
//                 isZoomed = !isZoomed;
//         }
//         // Hold to zoom (hold key to zoom, release to unzoom)
//         else
//         {
//             if (Input.GetKeyDown(zoomKey)) isZoomed = true;
//             else if (Input.GetKeyUp(zoomKey)) isZoomed = false;
//         }

//         // Smooth FOV transition
//         float targetFOV = isZoomed ? zoomFOV : fov;
//         playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, zoomStepTime * Time.deltaTime);
//     }
// }
