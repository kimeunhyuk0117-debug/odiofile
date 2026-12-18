using UnityEngine;

public class ExperienceOrb : MonoBehaviour
{
    public float expValue=15;      // 보석이 주는 경험치량
    public float moveSpeed = 8f;      // 끌려가는 속도
    public float magnetRange = 3f;    // 자석 범위

    private Transform player;
    private bool isMagnetized = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        player = playerObj.transform;
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        
        if (distance <= magnetRange)
        {
            isMagnetized = true;
        }

        if (isMagnetized)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GameManager.instance.AddEXP(expValue); 
            Destroy(gameObject);
        }
    }
}
