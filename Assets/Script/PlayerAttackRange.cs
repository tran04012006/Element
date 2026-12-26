using System.Collections.Generic;
using UnityEngine;

// Gan tren object Attack (con cua Monk). Trigger luon bat, chi ghi nho enemy dang dung trong tam danh.
// Sat thuong do animation event PlayerController.DealDamage gay ra, giong Attack.cs cua Water.
public class PlayerAttackRange : MonoBehaviour
{
    private BoxCollider2D _boxCollider2D;
    private readonly List<EnemyController> enemies = new List<EnemyController>();

    private void Awake()
    {
        _boxCollider2D = GetComponent<BoxCollider2D>();
    }

    public void SetOffset(Vector2 offset)
    {
        // chi gan khi doi huong, tranh tao lai collider moi frame
        if (_boxCollider2D.offset != offset)
            _boxCollider2D.offset = offset;
    }

    public void DealDamage(int damage, Vector2 sourcePos)
    {
        // duyet nguoc: enemy chet se tat collider va co the bi xoa khoi list ngay trong vong lap
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] != null)
                enemies[i].ReceiveHit(damage, sourcePos);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
            return;

        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null && !enemies.Contains(enemy))
            enemies.Add(enemy);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
            enemies.Remove(other.GetComponent<EnemyController>());
    }
}
