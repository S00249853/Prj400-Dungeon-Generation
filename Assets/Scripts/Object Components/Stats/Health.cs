using UnityEngine;

public class Health : MonoBehaviour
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
    }

    void Hurt(int damage)
    {
        _currentHealth -= damage;
    }
}
