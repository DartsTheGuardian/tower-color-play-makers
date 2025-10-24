using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    Transform cam;
    Transform cameraPivot;
    
    Vector2 lastClickPosition;
    Vector2 currentRotation;
    Vector2 inertiaVelocity;
    Vector2 keyDirection;

    bool gameHasEnded = false;
    bool isSwiping = false;
    bool isHoldingKey = false;
    float towerHeighestPoint;

    void Start()
    {
        cam = GameManager.instance.ReturnCamera();
        cameraPivot = GameManager.instance.ReturnCameraPivot();
    }

    void OnEnable()
    {
        TowerSpawner.onNewHighPoint += UpdateHeighestPoint;
        GameManager.OnGameEnd += GameHasEnded;
    }

    void OnDisable()
    {
        TowerSpawner.onNewHighPoint -= UpdateHeighestPoint;
        GameManager.OnGameEnd -= GameHasEnded;
    }

    void LateUpdate()
    {
        if (gameHasEnded) TurnOverTime();

        if (!GameManager.isPlaying) return;

        UpdateCameraPosition();
        UpdateCameraMovement();
    }

    void UpdateCameraPosition()
    {
        cam.transform.position = Vector3.Lerp(cam.transform.position,
        new Vector3(cam.transform.position.x, towerHeighestPoint, cam.transform.position.z),
        1 * Time.deltaTime);
    }

    void UpdateCameraMovement()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isSwiping = true;
            lastClickPosition = Pointer.current.position.ReadValue();
            inertiaVelocity = Vector2.zero;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isSwiping = false;
        }

        if (!isHoldingKey)
        {
            if (isSwiping)
            {
                Vector2 _mouseDelta = Pointer.current.position.ReadValue() - lastClickPosition;
                lastClickPosition = Pointer.current.position.ReadValue();

                inertiaVelocity = new Vector2(_mouseDelta.x, 0) * DataManager.ROTATION_SPEED * Time.deltaTime;
            }
            else
            {
                inertiaVelocity = Vector2.Lerp(inertiaVelocity, Vector2.zero, Time.deltaTime * DataManager.INERTIA_DAMPING);
            }

            if (inertiaVelocity.sqrMagnitude < Mathf.Pow(DataManager.STOP_THRESHOLD, 2))
            {
                inertiaVelocity = Vector2.zero;
            }

            currentRotation += inertiaVelocity;
        }

        if (keyDirection != Vector2.zero) currentRotation += keyDirection;
        Quaternion _rotation = Quaternion.Euler(0f, currentRotation.x, 0f);
        cameraPivot.rotation = _rotation;
    }

    public void TurnLeft(InputAction.CallbackContext _ctx)
    {
        if (_ctx.started)
        {
            isHoldingKey = true;
            keyDirection = new Vector2(DataManager.KEY_DIRECTION_FORCE, 0);
        }

        if (_ctx.canceled)
        {
            isHoldingKey = false;
            keyDirection = Vector2.zero;
        }
    }

    public void TurnRight(InputAction.CallbackContext _ctx)
    {
        if (_ctx.started)
        {
            isHoldingKey = true;
            keyDirection = new Vector2(-DataManager.KEY_DIRECTION_FORCE, 0);
        }

        if (_ctx.canceled)
        {
            isHoldingKey = false;
            keyDirection = Vector2.zero;
        }
    }

    void TurnOverTime()
    {
        currentRotation += new Vector2(-0.1f, 0);
        Quaternion _rotation = Quaternion.Euler(0f, currentRotation.x, 0f);
        cameraPivot.rotation = _rotation;
    }

    void UpdateHeighestPoint(float _newPoint) { towerHeighestPoint = _newPoint; }
    void GameHasEnded() { gameHasEnded = true; }
}
