using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject spherePrefab;
    [SerializeField] GameObject cylinderPrefab;
    [SerializeField] GameObject cylinderSpawner;

    [Header("Particle System")]
    [SerializeField] GameObject cylinderPopSFX;

    Transform cam;
    Transform cameraPivot;
    Transform racket;
    Transform spherePlacement;

    public static GameManager instance;

    static public Color[] COLORS = new Color[3];
    const float MIN_RANGE = 0f, MAX_RANGE = 1f;
    int sphereColorIndex = 0;
    int totalCylinders;
    int totalCylindersDown;
    float cylindersGoal;

    static public int currentLevel = 1;

    public static Action OnGameStart;
    public static Action OnGameEnd;
    public static Action OnGameRestart;
    public static Action<float> OnCylinderCountUpdate;

    public static bool isPlaying = false;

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

        GenerateColors();
    }

    void OnEnable()
    {
        SphereBehavior.OnDeath += InstantiateSphereForPlayer;
        CylinderBehavior.OnSeparate += IncreaseCylindersDown;
    }

    void OnDisable()
    {
        SphereBehavior.OnDeath -= InstantiateSphereForPlayer;
        CylinderBehavior.OnSeparate -= IncreaseCylindersDown;
    }

    void Start()
    {
        Application.targetFrameRate = DataManager.TARGET_FRAMERATE;
        totalCylinders = DataManager.CYLINDER_PER_SPAWNER * DataManager.TOWER_HEIGHT;
        cylindersGoal = totalCylinders * DataManager.PERCENTAGE_OF_TOTAL_CYLINDERS;
    }

    public void InstantiateSphereForPlayer()
    {
        GameObject _sphere = Instantiate(spherePrefab, spherePlacement.position, Quaternion.identity);
        if (spherePlacement.childCount == 0) _sphere.transform.parent = spherePlacement;
        else Destroy(_sphere);

        IncreaseColorIndex();
    }

    void GenerateColors()
    {
        for (int i = 0; i < 3; i++)
        {
            COLORS[i] = new Color(RandomValue(), RandomValue(), RandomValue());
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
    }

    public void IncreaseColorIndex()
    {
        sphereColorIndex++;
        if (sphereColorIndex > COLORS.Length - 1) sphereColorIndex = 0;
    }

    void IncreaseCylindersDown()
    {
        totalCylindersDown++;
        OnCylinderCountUpdate?.Invoke(totalCylindersDown / cylindersGoal);
        CheckForVictory();
    }

    void CheckForVictory()
    {
        if (!isPlaying) return;

        if (totalCylindersDown >= cylindersGoal)
        {
            isPlaying = false;
            // Debug.Log("Victory !");
            SoundManager.instance.PlaySFX(3, transform);
            OnGameEnd?.Invoke();
        }
    }

    public void StartGame()
    {
        OnGameStart?.Invoke();
        StartCoroutine(WaitUntilEndOfStartAnimation());
    }

    public void RestartGame()
    {
        OnGameRestart?.Invoke();
        GenerateColors();

        currentLevel++;
        isPlaying = false;
        totalCylindersDown = 0;

        StartCoroutine(WaitUntilEndOfEndAnimation());
    }

    public void RegisterPlayer(PlayerController _player)
    {
        cam = _player.cam;
        cameraPivot = _player.cameraPivot;
        racket = _player.racket;
        spherePlacement = _player.spherePlacement;
    }

    IEnumerator WaitUntilEndOfStartAnimation()
    {
        yield return new WaitForSeconds(DataManager.DURATION_OF_START_ANIM + DataManager.WAIT_AFTER_START_ANIM);
        isPlaying = true;
        InstantiateSphereForPlayer();
    }

    IEnumerator WaitUntilEndOfEndAnimation()
    {
        yield return new WaitForSeconds(DataManager.FADE_TIME);
        isPlaying = false;
        SceneManager.LoadScene(0);
    }

    public GameObject ReturnSpherePrefab() { return spherePrefab; }
    public GameObject ReturnCylinderPrefab() { return cylinderPrefab; }
    public GameObject ReturnCylinderSpwaner() { return cylinderSpawner; }
    public Transform ReturnCamera() { return cam; }
    public Transform ReturnCameraPivot() { return cameraPivot; }
    public Transform ReturnRacket() { return racket; }
    public GameObject ReturnCylinderPop() { return cylinderPopSFX; }
    public int ReturnSphereColorIndex() { return sphereColorIndex; }
    float RandomValue() { return UnityEngine.Random.Range(MIN_RANGE, MAX_RANGE); }

}
