/*********************************************************************/
// * \file   ChasePlayerAction.cs
// * \brief  プレイヤーを追跡するためのActionクラス
// *
// * \author 成田悠真
/*********************************************************************/

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

/// <summary>
/// プレイヤーを追跡するためのActionクラス
/// </summary>
[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "ChasePlayerAction", 
    story: "プレイヤーを追跡するAction",
    category: "Action",
    id: "d50b19ea365cc75393a867369e2c8f6c")]
public partial class ChasePlayerAction : Action
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [SerializeReference]
    public BlackboardVariable<GameObject> Target;

    [SerializeField]
    private float stoppingDistance = 1.5f;

    private EnemyMovement movement;

    //=====================================================================
    // アクション開始時の処理
    //=====================================================================

    protected override Status OnStart()
    {
        movement = GameObject.FindWithTag("Enemy")?.GetComponent<EnemyMovement>();

        return movement == null ? Status.Failure : Status.Running;
    }

    //=====================================================================
    // アクション更新時の処理
    //=====================================================================

    protected override Status OnUpdate()
    {
        if(Target.Value == null)
        {
            movement.Stop();
            return Status.Failure;
        }

        // プレイヤーとの距離を計算
        float distance = 
            Vector3.Distance(movement.transform.position, Target.Value.transform.position);

        if(distance <= stoppingDistance)
        {
            movement.Stop();
            return Status.Success;
        }

        movement.MoveTo(Target.Value.transform.position);

        return Status.Running;
    }

    //=====================================================================
    // アクション終了時の処理
    //=====================================================================

    protected override void OnEnd()
    {
        if(movement != null) {  movement.Stop(); }
    }
}

