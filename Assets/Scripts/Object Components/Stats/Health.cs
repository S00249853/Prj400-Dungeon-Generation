using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Health : MonoBehaviour, IDamagable
{
    [SerializeField] int _maxHealth;
   [SerializeField] int _currentHealth;

    Coroutine _elementalEffect;

    void Start()
    {
        _currentHealth = _maxHealth;
    }

    void Heal(int amount)
    {
        _currentHealth += amount;
        if (_currentHealth > _maxHealth)
        {
            _currentHealth = _maxHealth;
        }
    }

    public void ApplyDamage(int damage)
    {
       _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void ElementalEffect(Element element)
    {
        switch (element)
        {
            case Element.None:
                break;
            case Element.Fire:
                _elementalEffect = StartCoroutine(BurnRoutine());
                 break;
            case Element.Ice:
                _elementalEffect = StartCoroutine(FreezeRoutine());
                break;

        }

    }

    IEnumerator FreezeRoutine()
    {
        //Material material = GetComponent<Material>();
        //Color original = material.color;
        //material.color = Color.lightBlue;
        switch(gameObject.tag)
        {
            case "Player":
                PlayerMovement player = GetComponent<PlayerMovement>();
                // stop player movement
                yield return new WaitForSeconds(3f);
                // reset player movement
                break;

            case "Enemy":
                EnemyAI enemy = GetComponent<EnemyAI>();
                enemy.Frozen = true;
                yield return new WaitForSeconds(3f);
                enemy.Frozen = false;
                break;
                
            default:
                break;
        }
        //material.color = original;
    }

    IEnumerator BurnRoutine()
    {
        //Material material = GetComponent<Material>();
        //Color original = material.color;
        //material.color = Color.orangeRed;
        int tick = 5;
        while (tick > 0)
        {
            ApplyDamage(5);
            yield return new WaitForSeconds(2f);
            tick--;
        }
        //material.color = original;
    }
}
