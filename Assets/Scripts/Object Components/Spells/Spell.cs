using System;
using System.Collections;
using UnityEditor.Timeline;
using UnityEngine;

public enum Element
{
    None,
    Fire,
    Ice
}
public class Spell : MonoBehaviour
{
    public Vector3 Velocity;

    [SerializeField] Element element = Element.None;
    [SerializeField] int _damage;
    Rigidbody _rb;

    Coroutine _countdown;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _countdown = StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        yield return new WaitForSeconds(10f);
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        IDamagable health;
        if (collision.gameObject.TryGetComponent<IDamagable>(out health))
        {
            health.ApplyDamage(_damage);
            health.ElementalEffect(element);
        }

        Destroy(this.gameObject);
    }

    private void Update()
    {
        _rb.linearVelocity = (Velocity.normalized * 7);
    }
}
