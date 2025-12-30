using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invader : MonoBehaviour
{
    [SerializeField] private Sprite[] spritesVariant;
    [SerializeField] private float animationTime = 1.0f;
    public Action invaderDestroed;
    private int currentVariantIndex = 0;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();   
    }

    private void Start()
    {
        InvokeRepeating(nameof(spriteChanging), animationTime, animationTime);
    }

    private void spriteChanging()
    {
        currentVariantIndex++;
        if (currentVariantIndex >= spritesVariant.Length)
        {
            currentVariantIndex = 0;
        }
        spriteRenderer.sprite = spritesVariant[currentVariantIndex];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Laser"))
        {
            invaderDestroed.Invoke();
            Debug.Log("1");
            gameObject.SetActive(false);
        }
    }
}
