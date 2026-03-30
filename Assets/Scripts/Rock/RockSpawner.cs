using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    [SerializeField]
    private MineableRock rockPrefab;

    [SerializeField]
    private int columnCount;

    [SerializeField]
    private int rowCount;

    [SerializeField]
    private float xSpacing;

    [SerializeField]
    private float zSpacing;

    [SerializeField]
    private Vector3 startOffset;

    [SerializeField]
    private float respawnDelay;

    private MineableRock[,] rocks;

    private void Start()
    {
        rocks = new MineableRock[columnCount, rowCount];
        SpawnAllRocks();
    }

    private void SpawnAllRocks()
    {
        for(int x = 0; x < columnCount; x++)
        {
            for(int z = 0; z < rowCount; z++)
            {
                SpawnRock(x, z);
            }
        }
    }

    private void SpawnRock(int x, int z)
    {
        Vector3 spawnPosition = transform.position + startOffset + new Vector3(x * xSpacing, 0f, z * zSpacing);

        MineableRock rock = Instantiate(rockPrefab, transform);
        rock.transform.localPosition = spawnPosition;
        rock.transform.localRotation = Quaternion.identity;

        rock.Init(this, x, z);
        rocks[x, z] = rock;
    }

    public void OnRockMined(int x, int z)
    {
        rocks[x, z] = null;
        StartCoroutine(RespawnRock(x, z));
    }

    private IEnumerator RespawnRock(int x, int z)
    {
        yield return new WaitForSeconds(respawnDelay);
        SpawnRock(x, z);
    }
}