using System;
using System.Collections;
using UnityEngine;

public class CylinderSpawner : MonoBehaviour
{
    bool hasCreatedAllCylinders = false;
    bool hasZeroCylinders = false;
    public static Action<GameObject> onNoneCylinders;

    public void SpawnCylinders(bool _misplacement)
    {
        for (int i = 0; i < DataManager.CYLINDER_PER_SPAWNER; i++)
        {
            float _misDist = 0;
            if (_misplacement) _misDist = 1;

            float _radians = _misDist + i * 2 * Mathf.PI / DataManager.CYLINDER_PER_SPAWNER;

            float _horizontal = Mathf.Cos(_radians);
            float _vertical = Mathf.Sin(_radians);

            Vector3 _spawnDir = new Vector3(_horizontal, 0, _vertical);

            Vector3 _spawnPoint = transform.position + _spawnDir * DataManager.SPAWNER_RADIUS;

            GameObject _cylinder = Instantiate(GameManager.instance.ReturnCylinderPrefab(), _spawnPoint, Quaternion.identity);
            _cylinder.transform.parent = transform;
            _cylinder.GetComponent<CylinderBehavior>().UpdateSpawnHeight(transform.position.y);
        }

        hasCreatedAllCylinders = true;
    }

    void Update()
    {
        if (!hasCreatedAllCylinders) return;
        if (hasZeroCylinders) return;

        CheckIfAnyChildrenLeft();
    }

    void CheckIfAnyChildrenLeft()
    {
        if (transform.childCount == 0)
        {
            onNoneCylinders?.Invoke(gameObject);
            hasZeroCylinders = true;
        }
    }

    public void UnlockCylinders()
    {
        foreach (Transform _child in transform)
        {
            Rigidbody _rb = _child.GetComponent<Rigidbody>();
            _rb.angularDamping = DataManager.DAMPING;
            _rb.linearDamping = DataManager.DAMPING;
            _rb.isKinematic = false;

            _child.GetComponent<CylinderBehavior>().Unlock();
        }
    }
}
