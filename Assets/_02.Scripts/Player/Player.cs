using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerStat : MonoBehaviour
{
    private float MaxHp;
    private float Hp;
    private float Damage;
    private bool isDead = false;
    public static event Action OnGameOver; 

    void Start()
    {
        MaxHp = 100;
        Hp = MaxHp;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (collision.TryGetComponent<Enemy>(out Enemy enemy))
            {
                int enemyDamage = enemy.Damage;
                Hp -= enemyDamage;

                if (Hp <= 0)
                {
                    Hp = 0;
                    isDead = true;
                    
                    OnGameOver?.Invoke();
                }
            }
        }
    }
}
