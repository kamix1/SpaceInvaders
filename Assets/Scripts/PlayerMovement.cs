using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{

    [SerializeField] private float speed = 5f;
    [SerializeField] private Projectile laser;
    private bool isActive = false;


    private void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            this.transform.position += Vector3.left * speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            this.transform.position += Vector3.right * speed * Time.deltaTime;
        }

        if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (!isActive)
        {
            Projectile projectile = Instantiate(this.laser, transform.position, Quaternion.identity);
            projectile.destroyed += LaserDestroyed; 
            isActive = true;
        }
    }

    private void LaserDestroyed()
    {
        isActive = false;
    }
}
