using UnityEngine.UI;
using UnityEngine;

public class TransitionUI : MonoBehaviour
{
    Image image;
    bool fadeIn = false, fadeOut = false;
    float t = 0f;
    void Start()
    {
        image = GetComponent<Image>();
        FadeOut();
    }

    void OnEnable()
    {
        GameManager.OnGameRestart += FadeIn;
    }

    void OnDisable()
    {
        GameManager.OnGameRestart -= FadeIn;
    }

    // Update is called once per frame
    void Update()
    {
        if (fadeOut)
        {
            image.color = new Color(0, 0, 0, Mathf.Lerp(image.color.a, 0, t));
            t += DataManager.FADE_TIME * Time.deltaTime;
            if (t >= 1)
            {
                t = 0;
                fadeOut = false;
            }
        }

        if (fadeIn)
        {
            image.color = new Color(0, 0, 0, Mathf.Lerp(image.color.a, 1, t));
            t += DataManager.FADE_TIME * Time.deltaTime;
            if (t >= 1)
            {
                t = 0;
                fadeIn = false;
            }
        }
    }

    public void FadeOut() { fadeOut = true; }
    public void FadeIn() { fadeIn = true; }
}
