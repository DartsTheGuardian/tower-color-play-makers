using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SphereBehavior : MonoBehaviour
{
    Rigidbody rb;
    Material sphereMat;
    bool hasBeenThrowed = false;
    bool hasBounceOnRacket = false;
    float timer;

    Transform racket;
    public static Action OnDeath;
    public static Action<Color> OnColorChange;

    static Vector3 UPWARDS_FORCE = new Vector3(0f, 25f, 0f);
    const float FORCE_MULTIPLIER = 100f;
    const float VARIATION_ON_BOUNCE = 20f;
    const float VELOCITY_REDUCTION_ON_BOUNCE = 20f;
    const float LIFE_TIME = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        sphereMat = GetComponent<MeshRenderer>().material;
        racket = GameManager.instance.ReturnRacket();

        timer = LIFE_TIME;
        FetchMatColor();
    }

    void Update()
    {
        if (!GameManager.isPlaying) { Destroy(gameObject); return; }

        if (hasBeenThrowed) timer -= Time.deltaTime;
        if (timer <= 0 || Vector3.Distance(transform.position, racket.transform.position) > 20) DeployNewSphere();
    }

    void OnCollisionEnter(Collision collision)
    {
        hasBounceOnRacket = (collision.collider.transform == racket.transform && !hasBounceOnRacket) ? true : false;
        Bounce();
    }

    public void IsThrown(Vector3 _direction)
    {
        rb.isKinematic = false;
        transform.parent = null;
        hasBeenThrowed = true;

        rb.AddForce(_direction * FORCE_MULTIPLIER + UPWARDS_FORCE);
    }

    void Bounce()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        timer = LIFE_TIME;

        SoundManager.instance.PlaySFX(0, transform);

        Vector3 _direction;

        if (hasBounceOnRacket)
        {
            Vector3 _randomDirection = new Vector3(UnityEngine.Random.Range(-VARIATION_ON_BOUNCE, VARIATION_ON_BOUNCE)
            , UnityEngine.Random.Range(0, VARIATION_ON_BOUNCE)
            , 0);

            _direction = racket.forward * (FORCE_MULTIPLIER / 2) + _randomDirection + UPWARDS_FORCE;
        }
        else
        {
            Ray _ray = new Ray(transform.position, racket.position - transform.position);
            _direction = _ray.direction * (FORCE_MULTIPLIER / 2) + UPWARDS_FORCE;
        }

        rb.AddForce(_direction);

        rb.linearVelocity /= VELOCITY_REDUCTION_ON_BOUNCE;
        rb.angularVelocity /= VELOCITY_REDUCTION_ON_BOUNCE;
    }

    public void DeployNewSphere()
    {
        OnDeath?.Invoke();
        Destroy(gameObject);
    }

    public void UpdateColor(Color _color)
    {
        sphereMat.color = _color;
        OnColorChange?.Invoke(sphereMat.color);
    }

    void FetchMatColor()
    {
        sphereMat.color = GameManager.COLORS[GameManager.instance.ReturnSphereColorIndex()];
        OnColorChange?.Invoke(sphereMat.color);
    }
    public Color ReturnMatColor() { return sphereMat.color; }

}
