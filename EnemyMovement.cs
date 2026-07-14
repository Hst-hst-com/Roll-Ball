using UnityEngine;
using UnityEngine.AI;
public class EnemyMovement : MonoBehaviour
{
    // 指向玩家变换组件的引用
    public Transform player;
    // 用于寻路的 NavMeshAgent 组件引用
    private NavMeshAgent navMeshAgent;
    // Start 函数在第一帧更新前调用
    void Start()
    {
        // 获取并存储挂载在本对象上的 NavMeshAgent 组件
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    // Update 函数每帧调用一次
    void Update()
    {
        // 若存在玩家的引用...
        if (player != null)
        {
            // 将敌人的目标位置设为玩家当前位置
            navMeshAgent.SetDestination(player.position);
        }
    }
}