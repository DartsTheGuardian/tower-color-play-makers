using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartMenuUI : MonoBehaviour
{
    CanvasGroup canvasGroup;
    [SerializeField] Image startBtn;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] CanvasGroup progressBar;
    [SerializeField] Image fillBar;
    [SerializeField] TextMeshProUGUI percentageText;

    Color fillColor;

    void OnEnable()
    {
        GameManager.OnGameStart += InGameConfig;
        GameManager.OnCylinderCountUpdate += UpdateProgress;
        SphereBehavior.OnColorChange += UpdateFillColor;
    }

    void OnDisable()
    {
        GameManager.OnGameStart -= InGameConfig;
        GameManager.OnCylinderCountUpdate -= UpdateProgress;
        SphereBehavior.OnColorChange -= UpdateFillColor;
    }

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        GameStartUpConfig();

        startBtn.GetComponent<Button>().onClick.AddListener(() => GameManager.instance.StartGame());
        startBtn.GetComponent<Button>().onClick.AddListener(() => SoundManager.instance.PlaySFX(2, transform));
    }

    public void GameStartUpConfig()
    {
        isInteracble(true);

        ShowButton();
        ShowLevelText();
        HideProgressBar();

        UpdateProgress(0);
        UpdateLevel();
    }

    void InGameConfig()
    {
        isInteracble(false);

        HideButton();
        ShowLevelText();
        StartCoroutine(WaitUntilStartCompletion());
    }

    void UpdateProgress(float _progress)
    {
        fillBar.fillAmount = _progress;
        percentageText.text = $"{Mathf.Clamp(Mathf.Round(_progress * 100), 0, 100)} %";
    }

    void UpdateLevel()
    {
        levelText.text = $"Niveau {GameManager.currentLevel}";
    }

    IEnumerator WaitUntilStartCompletion()
    {
        yield return new WaitForSeconds(DataManager.DURATION_OF_START_ANIM + DataManager.WAIT_AFTER_START_ANIM);
        ShowProgressBar();
    }

    void UpdateFillColor(Color _color)
    {
        fillColor = _color;
        fillColor.a = 0.7f;
    }

    void Update()
    {
        fillBar.color = Color.Lerp(fillBar.color, fillColor, Time.deltaTime * 10f);
    }

    public void isInteracble(bool _interacble) { canvasGroup.interactable = _interacble; canvasGroup.blocksRaycasts = _interacble; }

    public void ShowButton() { startBtn.color = Color.white; startBtn.raycastTarget = true; }
    public void HideButton() { startBtn.color = Color.clear; startBtn.raycastTarget = false; }

    public void ShowLevelText() { levelText.color = Color.white; }
    public void HideLevelText() { levelText.color = Color.clear; }

    public void ShowProgressBar() { progressBar.alpha = 1; }
    public void HideProgressBar() { progressBar.alpha = 0; }

    public void UpdateLevelText(int _level) { levelText.text = $"Niveau {_level}"; }
}
