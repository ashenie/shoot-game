using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.EventSystems;

public class DestructibleCrate : MonoBehaviour
{
    public static event EventHandler OnAnyDestroy;

    private GridPosition gridPosition;

    [SerializeField] private Transform crateDestroyed;

    private void Start()
    {
        gridPosition =LevelGrid.Instance.GetGridPosition(transform.position);
    }

    public GridPosition GetGridPosition()
    {
        return gridPosition;
    }
    public void Damage()
    {
        Destroy(gameObject);
        Transform crateDestroyedTransform = Instantiate(crateDestroyed,transform.position,transform.rotation);
        ApplyExplosionToChildren(crateDestroyedTransform,150f,transform.position,10f);
        OnAnyDestroy?.Invoke(this, EventArgs.Empty);
    }

    private void ApplyExplosionToChildren(Transform root, float explosionForec, Vector3 explosionPosition, float explosionRange)
    {
        foreach (Transform child in root)
        {
            if (child.TryGetComponent<Rigidbody>(out Rigidbody childRigidbody))
            {
                childRigidbody.AddExplosionForce(explosionForec, explosionPosition, explosionRange);
            }

            ApplyExplosionToChildren(child, explosionForec, explosionPosition, explosionRange);
        }
    }
}
