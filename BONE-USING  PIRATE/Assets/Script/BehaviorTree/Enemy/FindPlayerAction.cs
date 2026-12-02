/*********************************************************************/
// * \file   FindPlayerAction.cs
// * \brief  プレイヤーを検知するためのActionクラス
// *
// * \author 成田悠真
/*********************************************************************/

using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

/// <summary>
/// プレイヤーを検知するためのActionクラス
/// </summary>
[Serializable, GeneratePropertyBag]
[NodeDescription(
    name    : "FindPlayerAction", 
    story   : "プレイヤー検知用Action", 
    category: "Action", 
    id      : "0b82384cb8b4373aec9371321c64a66b")]
public partial class FindPlayerAction : Action
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [SerializeReference]
    public BlackboardVariable<GameObject> Target;

    private PlayerDetector detector;

    //=====================================================================
    // アクション開始時の処理
    //=====================================================================

    protected override Status OnStart()
    {
        // プレイヤー検知用のコンポーネントを取得
        // ?はnullチェック
        detector = GameObject.FindWithTag("Enemy")?.GetComponent<PlayerDetector>();

        return detector == null ? Status.Failure : Status.Running;
    }

    //=====================================================================
    // アクション更新時の処理
    //=====================================================================

    protected override Status OnUpdate()
    {
        if(detector == null) { return Status.Failure; }

        // プレイヤーを検知できた場合はターゲットに設定して成功を返す
        // outは、C++でいう参照渡しのようなもの
        if(detector.TryFindPlayer(out Transform player))
        {
            Target.Value = player.gameObject;
            return Status.Success;
        }

        Target.Value = null;
        return Status.Failure;
    }
}

