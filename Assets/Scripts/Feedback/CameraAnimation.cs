using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Animation))]
public class CameraAnimation : MonoBehaviour
{
    Animation anim;
    void Start()
    {
        anim = GetComponent<Animation>();
    }

    void OnEnable()
    {
        GameManager.OnGameStart += StartUpAnimation;
        GameManager.OnGameEnd += EndingAnimation;
    }

    void OnDisable()
    {
        GameManager.OnGameStart -= StartUpAnimation;
        GameManager.OnGameEnd -= EndingAnimation;
    }

    public void StartUpAnimation()
    {
        AnimationClip _clip = new AnimationClip();
        _clip.legacy = true;

        //Up Movement
        AnimationCurve _curveUp = AnimationCurve.EaseInOut(0, GameManager.instance.ReturnCamera().position.y, DataManager.DURATION_OF_START_ANIM, TowerSpawner.heighestPoint);
        _clip.SetCurve(string.Empty, typeof(Transform), "localPosition.y", _curveUp);

        // Turn Movement
        AnimationCurve _curveTurn = AnimationCurve.EaseInOut(0, 0, DataManager.DURATION_OF_START_ANIM, 360);
        _clip.SetCurve(string.Empty, typeof(Transform), "localEulerAngles.y", _curveTurn);

        anim.AddClip(_clip, "StartUp");
        anim.Play("StartUp");
    }

    public void EndingAnimation()
    {
        AnimationClip _clip = new AnimationClip();
        _clip.legacy = true;

        //Go to Position (Y)
        AnimationCurve _curveUp = AnimationCurve.EaseInOut(0, GameManager.instance.ReturnCamera().position.y, DataManager.DURATION_OF_START_ANIM, TowerSpawner.heighestPoint);
        _clip.SetCurve(string.Empty, typeof(Transform), "localPosition.y", _curveUp);

        //Go to Position (Z)
        AnimationCurve _curveFwd = AnimationCurve.EaseInOut(0, DataManager.Z_CAM_POS_AFTER_WIN, DataManager.DURATION_OF_END_ANIM, DataManager.Z_CAM_POS_AFTER_WIN * 2);
        _clip.SetCurve(Camera.main.name, typeof(Transform), "localPosition.z", _curveFwd);

        anim.AddClip(_clip, "Ending");
        anim.Play("Ending");
    }
}
