using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float enemyHP;
    [SerializeField] private GameObject enemyExplosion;
    private bool toDestroy = false;
    private float initEnemyHP;

    private void Awake()
    {
        initEnemyHP = enemyHP;
    }

    private void Update()
    {
        if (enemyHP <= 0) toDestroy = true;
        if (toDestroy)
        {
            Instantiate(enemyExplosion, transform.position, transform.rotation);
            Destroy(gameObject);
            toDestroy = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            enemyHP -= collision.gameObject.GetComponent<Bullet>().getBulletDmg();
        }
    }
}
