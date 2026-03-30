using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineableRock : MonoBehaviour
{
    /// <summary>
    /// 이 돌을 관리하는 스포너.
    /// </summary>
    private RockSpawner ownerSpawner;

    /// <summary>
    /// 이 돌의 가로 인덱스.
    /// </summary>
    private int xIndex;

    /// <summary>
    /// 이 돌의 세로 인덱스.
    /// </summary>
    private int zIndex;

    /// <summary>
    /// 스포너가 돌 생성 직후 호출하는 초기화 함수.
    /// </summary>
    public void Init(RockSpawner spawner, int x, int z)
    {
        ownerSpawner = spawner;
        xIndex = x;
        zIndex = z;
    }

    /// <summary>
    /// 플레이어가 돌을 캤을 때 호출된다.
    /// 자원 지급 후 자기 자리를 비우고 삭제된다.
    /// </summary>
    public void Mine(Player player)
    {
        if (player != null)
        {
            player.AddResource(1);
        }

        ownerSpawner.OnRockMined(xIndex, zIndex);
        Destroy(gameObject);
    }
}
