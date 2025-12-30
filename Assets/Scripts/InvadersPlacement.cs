using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvadersPlacement : MonoBehaviour
{
    public static InvadersPlacement Instance { get; private set; }
    [SerializeField] private GameObject[] invadersTypes;
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 11;
    [SerializeField] private float spacing = 2.0f;
    private int totalInvaders => rows * columns;

    private void Awake()
    {
        Instance = this;
        float width = (columns - 1) * spacing; 
        float height = (rows - 1) * spacing; 
        Vector3 center = transform.position + new Vector3(-width / 2, -height / 2);

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                Vector3 position = new Vector3(center.x + column * spacing, center.y + row * spacing, 0);
                GameObject invaderPrefab = invadersTypes[row % invadersTypes.Length];
                GameObject invader = Instantiate(invaderPrefab, position, Quaternion.identity, transform);
                
            }
        }
    }

    public int getTotalInvaders()
    {
        return totalInvaders;
    }
}