using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    [SerializeField] GameObject sfxPrefab;
    [SerializeField] AudioClip bounceBallSFX;
    [SerializeField] AudioClip cylinderPopSFX;
    [SerializeField] AudioClip buttonClickSFX;
    [SerializeField] AudioClip victorySFX;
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

    public void PlaySFX(int _index, Transform _spawnTransform, float _volume = 1f)
    {
        GameObject pop = Instantiate(sfxPrefab, _spawnTransform.position, Quaternion.identity);
        AudioSource audioSource = pop.GetComponent<AudioSource>();

        switch (_index)
        {
            case 0:
                audioSource.clip = bounceBallSFX;
                break;

            case 1:
                audioSource.clip = cylinderPopSFX;
                break;

            case 2:
                audioSource.clip = buttonClickSFX;
                break;

            case 3:
                audioSource.clip = victorySFX;
                break;

            default:
                break;
        }

        audioSource.pitch = Random.Range(0.8f, 1.2f);
        audioSource.volume = _volume;
        audioSource.Play();

        float clipLength = audioSource.clip.length;
        Destroy(pop, clipLength);
    }
}
