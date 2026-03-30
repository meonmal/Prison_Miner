using System.Collections.Generic;
using UnityEngine;

public class PlayerStack : MonoBehaviour
{
    [SerializeField]
    private GameObject stackPrefab;
    [SerializeField]
    private int maxStack = 20;
    [SerializeField]
    private float backOffset = 0.8f;
    [SerializeField]
    private float stackHeight = 0.35f;
    [SerializeField]
    private float heightOffset = 0.5f;

    private readonly List<Transform> stacks = new List<Transform>();
    private Vector3 lastMoveDirection = Vector3.forward;

    public int Count => stacks.Count;

    private void LateUpdate()
    {
        UpdateStackPositions();
    }

    public void SetMoveDirection(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude > 0.0001f)
        {
            lastMoveDirection = moveDirection.normalized;
        }
    }

    public void AddStack()
    {
        if (stacks.Count >= maxStack)
            return;

        GameObject obj = Instantiate(stackPrefab, transform);
        stacks.Add(obj.transform);

        UpdateStackPositions();
    }

    private void UpdateStackPositions()
    {
        Vector3 basePosition =
            transform.position
            + (-lastMoveDirection * backOffset)
            + (Vector3.up * heightOffset);

        for (int i = 0; i < stacks.Count; i++)
        {
            stacks[i].position = basePosition + (Vector3.up * i * stackHeight);
        }
    }
}