/*********************************************************************/
// * \file   PressurePlateController.cs
// * \brief  感圧板の制御クラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 感圧板を調べたときの個別処理クラス
/// </summary>
[RequireComponent(typeof(PressurePlateMovement))]
public class PressurePlateInteraction : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [Header("起動に必要な感圧板の震度")]
    [SerializeField]
    private float pressDepth = 0.1f;

    [Header("感圧板で起動する対象")]
    [SerializeField]
    private List<MonoBehaviour> targets = new();

    private PressurePlateMovement plateMovement;

    private bool isActivated = false;

    //=====================================================================
    // プロパティ
    //=====================================================================

    public bool IsActivated => isActivated;

    //=====================================================================
    // 初期化
    //=====================================================================

    private void Awake()
    {
        plateMovement = GetComponent<PressurePlateMovement>();
    }

    //=====================================================================
    // 更新処理
    //=====================================================================

    private void Update()
    {
        if(plateMovement.CurrentPressed < pressDepth) { isActivated = false; }

        if(isActivated) { return; }

        if(CanInteract()) { Interact(); }
    }

    //=====================================================================
    // インタラクト可能判定
    //=====================================================================

    protected bool CanInteract()
    {
        return plateMovement.CurrentPressed >= pressDepth;
    }

    //=====================================================================
    // インタラクト処理
    //=====================================================================

    protected void Interact()
    {
        Debug.Log("感圧板が起動しました");

        ActivateTargets();

        isActivated = true;
    }

    //=====================================================================
    // 起動対象のアクティベート処理
    //=====================================================================

    private void ActivateTargets()
    {
        foreach(MonoBehaviour target in targets)
        {
            if(target == null)
            {
                Debug.LogWarning("ターゲットが存在していません");
                continue;
            }

            if(target is IActivatable activatable)
            {
                Debug.Log($"{name}が{target.name}をアクティベートしました");
                activatable.Activate();
            }
            else
            {
                Debug.LogWarning($"{target.name}はIActivatableを実装していません");
            }
        }
    }
}
