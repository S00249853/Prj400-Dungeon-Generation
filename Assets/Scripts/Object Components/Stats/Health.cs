using UnityEngine;

public class Health : MonoBehaviour, IDamagable
{
    [SerializeField] int _maxHealth;
    int _currentHealth;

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
}
