using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CameraController : MonoBehaviour
{
    // 指向玩家游戏对象的引用
    public GameObject player;
    // 摄像机与玩家之间的距离
    private Vector3 offset;
    // Start 函数在第一帧更新前调用
    void Start()
    {
        // 计算摄像机与玩家初始位置的偏移量
        offset = transform.position - player.transform.position;
    }
    // LateUpdate 函数在所有 Update 函数执行完毕后，每帧调用一次
    void LateUpdate()
    {
        // 在游戏全程保持摄像机与玩家的偏移量不变
        transform.position = player.transform.position + offset;
    }
}