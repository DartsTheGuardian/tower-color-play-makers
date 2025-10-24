using System;
using System.Collections;
using UnityEngine;

public class TowerSpawner : MonoBehaviour
{
    public static float heighestPoint;
    public static Action<float> onNewHighPoint;
    public static TowerSpawner instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        BuildTower();
    }

    void OnEnable()
    {
        CylinderSpawner.onNoneCylinders += UpdateHighestPosition;
    }

    void OnDisable()
    {
        CylinderSpawner.onNoneCylinders -= UpdateHighestPosition;
    }

    void BuildTower()
    {
        for (int i = 1; i <= DataManager.TOWER_HEIGHT; i++)
        {
            heighestPoint = 1.35f * i;
            Vector3 _layerPos = transform.position + new Vector3(0, heighestPoint, 0);

            GameObject _layer = Instantiate(GameManager.instance.ReturnCylinderSpwaner(), _layerPos, Quaternion.identity);
            _layer.transform.parent = transform;
            CylinderSpawner _spawner = _layer.GetComponent<CylinderSpawner>();

            int _modulo = i % 2;
            bool _misplacement = Convert.ToBoolean(_modulo) ? true : false;

            // Debug.Log(_misplacement);

            _spawner.SpawnCylinders(_misplacement);
        }

        UpdateHighestPosition();
    }

    void UpdateHighestPosition(GameObject _layer = null)
    {
        int _high = _layer ? _layer.transform.GetSiblingIndex() : transform.childCount;
        if (_high < 3) return;

        int _index = Mathf.Clamp(_high - 3, 1, transform.childCount - 1);

        Transform _highestLayer = transform.GetChild(_index);
        heighestPoint = transform.GetChild(_index).position.y;

        onNewHighPoint?.Invoke(heighestPoint);
        UpdateBlockedLayers();

        if (_layer != null) Destroy(_layer);
        // Debug.Log(heighestPoint);
    }

    void UpdateBlockedLayers()
    {
        int _childCount = transform.childCount;
        if (_childCount == 0) return;

        int _start = _childCount - 1;
        int _end = Mathf.Max(0, _childCount - 9);

        for (int i = _start; i >= _end; i--)
        {
            Transform _child = transform.GetChild(i);

            if (_child.childCount == 0)
            {
                // Debug.Log("skip");
                continue;
            }

            if (_child.TryGetComponent(out CylinderSpawner _cs))
            {
                _cs.UnlockCylinders();
            }
        }
    }
}
