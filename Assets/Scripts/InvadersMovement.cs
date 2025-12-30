using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvadersMovement : MonoBehaviour
{
    [SerializeField] private AnimationCurve speed; 
    private Vector3 direction = Vector3.right;
    public int amountKilled { get; private set; }
    public float procentKilled;

    private void Start()
    {
        procentKilled = (float)amountKilled / (float)InvadersPlacement.Instance.getTotalInvaders();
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
            if (direction == Vector3.right && child.transform.position.x >= rightEdge.x-1)
            {
                flipDirection();
            } else if (direction == Vector3.left && child.transform.position.x <= leftEdge.x+1)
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
}
