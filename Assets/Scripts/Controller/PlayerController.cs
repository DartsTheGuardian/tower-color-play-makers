using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Vector2 lastClickPosition;
    float startTime = 0f;

    [Header("Transforms")]
    public Transform cam;
    public Transform cameraPivot;
    public Transform racket;
    public Transform spherePlacement;

    void Start()
    {
        GameManager.instance.RegisterPlayer(this);

        HideRacket();
    }

    void OnEnable()
    {
        SphereBehavior.OnDeath += HideRacket;
        GameManager.OnGameEnd += HideRacket;
    }

    void OnDisable()
    {
        SphereBehavior.OnDeath -= HideRacket;
        GameManager.OnGameEnd -= HideRacket;
    }

    void Update()
    {
        if (!GameManager.isPlaying) return;

        Vector2 _mousePos = Pointer.current.position.ReadValue();
        Vector3 _worldPos = new Vector3(_mousePos.x, _mousePos.y, DataManager.Z_POS_IN_FRONT_OF_CAMERA);
        racket.position = Camera.main.ScreenToWorldPoint(_worldPos);
        racket.rotation = Camera.main.transform.rotation;
    }

    public void PrepareThrow(InputAction.CallbackContext _ctx)
    {
        if (_ctx.started)
        {
            lastClickPosition = Pointer.current.position.ReadValue();
            startTime = Time.time;
        }

        if (_ctx.canceled)
        {
            Vector2 _endPos = Pointer.current.position.ReadValue();
            float _swipeTime = Time.time - startTime;
            Vector2 _swipeDistance = _endPos - lastClickPosition;

            if (_swipeTime < DataManager.MIN_SWIPE_TIME && _swipeDistance.magnitude < DataManager.MIN_SWIPE_DISTANCE)
            {
                ThrowSphere();
            }
        }
    }

    public void ThrowSphere()
    {
        Vector2 _screenPos = Pointer.current.position.ReadValue();
        Ray _ray = Camera.main.ScreenPointToRay(_screenPos);
        Vector3 _direction = _ray.direction;

        SphereBehavior _sphere = GetComponentInChildren<SphereBehavior>();
        if (_sphere) _sphere.IsThrown(_direction);
        else return;

        StartCoroutine(DeployRacket());
    }

    IEnumerator DeployRacket()
    {
        yield return new WaitForSeconds(DataManager.TIME_TO_DEPLOY_RACKET);
        ShowRacket();
    }

    void ShowRacket()
    {
        racket.gameObject.SetActive(true);
    }

    void HideRacket()
    {
        racket.gameObject.SetActive(false);
    }
}
