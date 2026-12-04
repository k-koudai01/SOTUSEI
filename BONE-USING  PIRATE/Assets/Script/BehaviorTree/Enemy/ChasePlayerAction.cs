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

    [SerializeReference]
    public BlackboardVariable<GameObject> Owner;

    [SerializeField]
    private float stoppingDistance = 1.5f;

    private EnemyMovement movement; 

    private PlayerDetector detector;

    //=====================================================================
    // アクション開始時の処理
    //=====================================================================

    protected override Status OnStart()
    {
        if(Owner == null || Owner.Value == null) { return Status.Failure; }
        if(Target == null) { return Status.Failure; }

        movement = Owner.Value.GetComponent<EnemyMovement>();
        detector = Owner.Value.GetComponent<PlayerDetector>();
        if(movement == null || detector == null) { return Status.Failure; }

        return Status.Running;
    }

    //=====================================================================
    // アクション更新時の処理
    //=====================================================================

    protected override Status OnUpdate()
    {
        if(Target == null || detector == null || movement == null) { return Status.Failure; }

        // 追跡中もプレイヤーが検知範囲内にいるか確認
        if(!detector.TryFindPlayer(out Transform player))
        {
            Target.Value = null;
            movement.Stop();
            return Status.Failure;
        }

        GameObject playerObject = player.gameObject;
        Target.Value = playerObject;

        float distanceX = Mathf.Abs(
            movement.transform.position.x - Target.Value.transform.position.x);
        if(distanceX <= movement.StoppingDistance)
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

