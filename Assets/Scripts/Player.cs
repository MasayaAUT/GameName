using System;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    public GameManager gameManager;
    public float speed;
    float horizontal;
    float vertical;

    public float range;
    public LayerMask layerMask;
    public List<Enemy.EnemyType> enemyTypes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");

        Move();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    private void Move()
    {
        Vector3 moveDirection = ((vertical * Vector3.forward) + (horizontal * Vector3.right)).normalized;
        moveDirection *= Time.deltaTime * speed;
        transform.transform.position += moveDirection;
    }

    void Attack()
    {
        TargetCtx ctx = new TargetCtx(transform.position, range, layerMask, enemyTypes);
        var pred = PredChain.Start(new InRange()).
            And(new IsAlive()).
            And(new LineOfSight()).
            Or(new IsType()).
            Build();

        foreach(Enemy enemy in gameManager.enemies)
        {
            if (pred.Check(enemy, ctx))
                enemy.TakeDamage();
        }
    }
}
