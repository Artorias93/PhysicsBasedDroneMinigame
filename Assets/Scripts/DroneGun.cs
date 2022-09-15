using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneGun : MonoBehaviour
{
    [SerializeField] private Transform gunTransform1;
    [SerializeField] private Transform gunTransform2;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float fireRate = 6;

    private float waitTillnextFire = 0;


    // Update is called once per frame
    void Update()
    {
        Fire();
    }

    void Fire()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            if (waitTillnextFire <= 0)
            {
                Instantiate(bullet, gunTransform1.position, gunTransform1.rotation);
                Instantiate(bullet, gunTransform2.position, gunTransform2.rotation);
                waitTillnextFire = 1;
            }
        }

        waitTillnextFire -= fireRate * Time.deltaTime;
    }
}
