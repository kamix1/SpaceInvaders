using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    public Action destroyed;
    [SerializeField] private float speed = 5f;
    [SerializeField] private Vector3 direction;

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;

       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        this.destroyed.Invoke();
        Destroy(gameObject);
    }
}
