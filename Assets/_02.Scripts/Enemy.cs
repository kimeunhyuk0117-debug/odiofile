using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int Damage; 
    private float MaxHp;
    private float Hp;
    private float Speed;
    
    private Transform player;

    private void Start()
    {
        Damage = 10;
        MaxHp = 15;
        Hp = MaxHp;
        Speed = 3f;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        player = playerObj.transform;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, player.position, Speed * Time.deltaTime);
    }
    
    
}
