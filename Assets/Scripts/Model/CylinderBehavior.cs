using System;
using UnityEngine;

public class CylinderBehavior : MonoBehaviour
{
    bool isActive = true;
    bool isUnlocked = false;
    bool isFlotting = false;
    bool hasChoseColor = false;
    Material cylinerMat;
    Rigidbody rb;

    const float DETECTION_RADIUS = 1.25f;
    const float MAX_DISTANCE_FROM_SPAWNER = 1f;
    const float EXPLOSION_FORCE = 1500f;
    const float UPWARDS_FORCE = 20f;
    const float EXPLOSION_RADIUS = 8f;
    const float SUBMERGED_DEPTH = 1f;
    const float DISPLACEMENT_AMOUNT = 2f;

    float spawnHeight;

    public static Action OnSeparate;
    public static Action<Transform, Color> OnDeath;
    public static Action<Transform, Color> OnUnlock;

    void Awake()
    {
        cylinerMat = GetComponent<MeshRenderer>().material;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!isActive) return;

        CheckDistanceFromSpawner();
    }

    void FixedUpdate()
    {
        // if(timeInWater >= MAX_TIME_IN_WATER)
        // {
        //     Destroy(rb);
        //     return;
        // }

        if (transform.position.y < 0)
        {
            if (!isFlotting) DestroySelf();

            rb.angularDamping = 5f;
            rb.linearDamping = 5f;

            float _displacementMultiplier = Mathf.Clamp01(-transform.position.y / SUBMERGED_DEPTH) * DISPLACEMENT_AMOUNT;
            rb.AddForce(new Vector3(0f, Mathf.Abs(Physics.gravity.y) * _displacementMultiplier, 0f), ForceMode.Acceleration);
        }


    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out SphereBehavior _sphere))
        {
            // if (isFlotting) return;

            if (!isUnlocked || (isFlotting && transform.position.y < 0))
            {
                _sphere.DeployNewSphere();
            }
            else if (_sphere.ReturnMatColor() != cylinerMat.color)
            {
                _sphere.UpdateColor(cylinerMat.color);
                return;
            }
            else
            {
                DeathLogic();
            }
        }
    }

    void CheckDistanceFromSpawner()
    {
        if (transform.position.y < spawnHeight - MAX_DISTANCE_FROM_SPAWNER && isUnlocked)
            SeparateSelf();
    }

    void DeathLogic()
    {
        isActive = false;
        OnDeath?.Invoke(transform, ReturnMatColor());
        SoundManager.instance.PlaySFX(1, transform);
        CheckForOtherCylinders();
        SeparateSelf();
        DestroySelf();
    }

    public void Unlock()
    {
        if (hasChoseColor) return;
        OnUnlock?.Invoke(transform, ReturnMatColor());
        FetchMatColor();
    }

    public void FetchMatColor()
    {
        // if (hasChoseColor) return;

        cylinerMat = GetComponent<MeshRenderer>().material;
        cylinerMat.color = GameManager.COLORS[UnityEngine.Random.Range(0, 3)];
        isUnlocked = true;
        hasChoseColor = true;
    }

    void CheckForOtherCylinders()
    {
        Collider[] _nearbyObjects = Physics.OverlapSphere(transform.position, DETECTION_RADIUS);

        foreach (Collider _c in _nearbyObjects)
        {
            if (_c.TryGetComponent(out CylinderBehavior _cb))
            {
                if (_cb.cylinerMat.color != cylinerMat.color)
                {
                    _c.attachedRigidbody.isKinematic = false;
                    _c.attachedRigidbody.AddExplosionForce(EXPLOSION_FORCE, transform.position, EXPLOSION_RADIUS, UPWARDS_FORCE, mode: ForceMode.Impulse);
                    continue;
                }

                if (!_cb.isActive) continue;

                _cb.DeathLogic();
            }
            else continue;
        }
    }

    void DestroySelf()
    {
        isActive = false;
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<BoxCollider>().enabled = false;
        transform.parent = null;
    }

    void SeparateSelf()
    {
        OnSeparate?.Invoke();

        isActive = false;
        transform.parent = null;
        rb.angularDamping = 0.1f;
        rb.linearDamping = 0.1f;

        isFlotting = Convert.ToBoolean(UnityEngine.Random.Range(0, 2));

        // Debug.Log(isFlotting);
    }

    public Color ReturnMatColor()
    {
        return cylinerMat.color;
    }

    public void UpdateSpawnHeight(float _height)
    {
        spawnHeight = _height;
    }
}
