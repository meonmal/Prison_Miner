using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float mineRange = 2.5f;

    [SerializeField]
    private float mineInterval = 0.3f;

    [SerializeField]
    private LayerMask rockLayer;

    private float mineTimer;
    private MineableRock currentTarget;
    private int resourceCount;
    private PlayerStack playerStack;

    private void Awake()
    {
        playerStack = GetComponent<PlayerStack>();
    }

    private void Update()
    {
        FindClosestRock();

        if (currentTarget == null)
        {
            mineTimer = 0f;
            return;
        }

        mineTimer += Time.deltaTime;

        if (mineTimer >= mineInterval)
        {
            mineTimer = 0f;
            currentTarget.Mine(this);
            playerStack.AddStack();
        }
    }

    private void FindClosestRock()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, mineRange, rockLayer);

        float closestDistance = float.MaxValue;
        MineableRock nearestRock = null;

        for (int i = 0; i < colliders.Length; i++)
        {
            MineableRock rock = colliders[i].GetComponent<MineableRock>();

            if (rock == null || !rock.gameObject.activeInHierarchy)
                continue;

            float distance = Vector3.Distance(transform.position, rock.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearestRock = rock;
            }
        }

        currentTarget = nearestRock;
    }

    public void AddResource(int amount)
    {
        resourceCount += amount;
        Debug.Log($"현재 자원 수: {resourceCount}");
    }
}
