/*********************************************************************/
// * \file   EnemyMovement.cs
// * \brief  敵の移動を制御するクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敵の移動を制御するクラス
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    private NavMeshAgent agent;

    //=====================================================================
    // 初期化
    //=====================================================================

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    //=====================================================================
    // 移動処理
    //=====================================================================

    public void MoveTo(Vector2 position)
    {
        if(!agent.isOnNavMesh) { return; }

        agent.isStopped = false;
        agent.SetDestination(position);
    }

    //=====================================================================
    // 停止処理
    //=====================================================================

    public void Stop()
    {
        if(!agent.isOnNavMesh) { return; }

        agent.isStopped = true;
        agent.ResetPath();
    }
}