using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager instance;

    [Header("Camera Controller")]
    public const float ROTATION_SPEED = 6f;
    public const float INERTIA_DAMPING = 3f;
    public const float STOP_THRESHOLD = 0.05f;
    public const float MIN_SWIPE_TIME = 0.1f;
    public const float MIN_SWIPE_DISTANCE = 10f;
    public const float KEY_DIRECTION_FORCE = 1f;

    [Header("Player Controller")]
    public const float TIME_TO_DEPLOY_RACKET = 0.2f;
    public const float Z_POS_IN_FRONT_OF_CAMERA = 1.5f;

    [Header("Cylinder Spawner")]
    public const int CYLINDER_PER_SPAWNER = 16;
    public const float SPAWNER_RADIUS = 3f;
    public const float DAMPING = 0.2f;

    [Header("Tower Spawner")]
    public const int TOWER_HEIGHT = 30;

    [Header("Game Manager")]
    public const int TARGET_FRAMERATE = 60;
    public const float PERCENTAGE_OF_TOTAL_CYLINDERS = 0.9f;

    [Header("Animation")]
    public const float DURATION_OF_START_ANIM = 5f;
    public const float DURATION_OF_END_ANIM = 2f;
    public const float WAIT_AFTER_START_ANIM = 0.5f;
    public const float WAIT_AFTER_END_ANIM = 2f;
    public const float Z_CAM_POS_AFTER_WIN = -10f;
    public const float FADE_TIME = 0.5f;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);
    }
}
