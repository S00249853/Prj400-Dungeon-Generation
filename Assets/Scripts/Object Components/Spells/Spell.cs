using System;
using UnityEditor.Timeline;
using UnityEngine;

public class Spell : MonoBehaviour
{
    public Vector3 Velocity;

    [SerializeField] int _damage;
    Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        IDamagable health;
        if (collision.gameObject.TryGetComponent<IDamagable>(out health))
        {
            health.ApplyDamage(_damage);
        }

        Destroy(this.gameObject);
    }

    private void Update()
    {
        _rb.linearVelocity = (Velocity.normalized * 7);
    }
}
