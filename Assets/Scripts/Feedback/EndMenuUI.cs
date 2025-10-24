using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EndMenuUI : MonoBehaviour
{
    CanvasGroup canvasGroup;
    [SerializeField] Image restartBtn;

    void OnEnable()
    {
        GameManager.OnGameEnd += PrepareEndGame;
        GameManager.OnGameRestart += HideButton;
    }

    void OnDisable()
    {
        GameManager.OnGameEnd -= PrepareEndGame;
        GameManager.OnGameRestart -= HideButton;
    }
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        HideButton();
        isInteracble(false);

        restartBtn.GetComponent<Button>().onClick.AddListener(() => GameManager.instance.RestartGame());
        restartBtn.GetComponent<Button>().onClick.AddListener(() => SoundManager.instance.PlaySFX(2, transform));
    }

    void PrepareEndGame()
    {
        StartCoroutine(WaitUntilEndCompletion());
    }

    IEnumerator WaitUntilEndCompletion()
    {
        yield return new WaitForSeconds(DataManager.DURATION_OF_END_ANIM + DataManager.WAIT_AFTER_END_ANIM);
        ShowButton();
        isInteracble(true);
    }

    public void isInteracble(bool _interacble) { canvasGroup.interactable = _interacble; canvasGroup.blocksRaycasts = _interacble; }

    public void ShowButton() { restartBtn.color = Color.white; restartBtn.raycastTarget = true; }
    public void HideButton() { restartBtn.color = Color.clear; restartBtn.raycastTarget = false; }
}
