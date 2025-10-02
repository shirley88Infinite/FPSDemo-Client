using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniMap : MonoBehaviour
{
    // Start is called before the first frame update
    private Transform player;

    void Start()
    {
        player = FightingManager.Instance.player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        // 追随玩家移动 始终在玩家上方40米
        transform.position = player.position + new Vector3(0, 60, 0);
        transform.rotation = Quaternion.Euler(90, player.transform.eulerAngles.y, 0);

    }
}
