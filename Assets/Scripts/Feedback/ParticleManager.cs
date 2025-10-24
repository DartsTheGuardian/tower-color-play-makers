using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    void OnEnable()
    {
        CylinderBehavior.OnDeath += PlayCylinderPop;
        CylinderBehavior.OnUnlock += PlayCylinderPop;
    }

    void OnDisable()
    {
        CylinderBehavior.OnDeath -= PlayCylinderPop;
        CylinderBehavior.OnUnlock -= PlayCylinderPop;
    }

    void PlayCylinderPop(Transform transform, Color _color)
    {
        GameObject _original = GameManager.instance.ReturnCylinderPop();
        if(_original.TryGetComponent(out ParticleSystemRenderer _psr))
        {
            _psr.sharedMaterial.color = _color;
        }

        GameObject _pop = Instantiate(GameManager.instance.ReturnCylinderPop(), transform.position, Quaternion.identity);
        Destroy(_pop, 1.5f);
    }
}
