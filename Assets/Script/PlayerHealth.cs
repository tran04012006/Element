using UnityEngine;

//tính máu của player
public class PlayerHealth : MonoBehaviour, IHealth
{
    public int maxHealth = 100;
    [SerializeField] private int current;

    public int Current => current;
    public int Max => maxHealth;
    public float Percent => maxHealth > 0 ? (float)current / maxHealth : 0f;
    public bool IsDead => current <= 0;

    private void Awake()
    {
        current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        current = Mathf.Max(0, current - amount);
    }

    public void Heal(int amount)
    {
        current = Mathf.Min(maxHealth, current + amount);
    }
}
