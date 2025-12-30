using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Invaders : MonoBehaviour
{
    [SerializeField] private AnimationCurve speed;
    private Vector3 direction = Vector3.right;
    public int amountKilled { get; private set; }
    
    [SerializeField] private Invader[] invadersTypes;
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 11;
    [SerializeField] private float spacing = 2.0f;
    private int totalInvaders => rows * columns;
    public float procentKilled => (float)amountKilled / (float)totalInvaders;

    private void Awake()
    {
        float width = (columns - 1) * spacing;
        float height = (rows - 1) * spacing;
        Vector3 center = transform.position + new Vector3(-width / 2, -height / 2);

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = new Vector3(center.x + column * spacing, center.y + row * spacing, 0);
                Invader invaderPrefab = invadersTypes[row % invadersTypes.Length];
                Invader invader = Instantiate(invaderPrefab, position, Quaternion.identity, transform);
                invader.invaderDestroed += InvaderKilled;
            }
        }
    }

    private void Update()
    {
        Vector3 leftEdge = Camera.main.ViewportToWorldPoint(Vector3.zero);
        Vector3 rightEdge = Camera.main.ViewportToWorldPoint(Vector3.right);
        transform.position += direction * speed.Evaluate(procentKilled) * Time.deltaTime;
        foreach (Transform child in transform)
        {
            if (!child.gameObject.activeInHierarchy)
            {
                continue;
            }
            if (direction == Vector3.right && child.transform.position.x >= rightEdge.x - 1)
            {
                flipDirection();
            }
            else if (direction == Vector3.left && child.transform.position.x <= leftEdge.x + 1)
            {
                flipDirection();
            }
        }
    }

    private void flipDirection()
    {
        direction *= -1.0f;
        Vector3 position = transform.position;
        position.y -= 1.0f;
        transform.position = position;
    }

    private void InvaderKilled()
    {
        amountKilled++;
    }
}
