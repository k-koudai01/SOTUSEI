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
[RequireComponent(typeof(PressurePlateController))]
public class PressurePlateInteraction : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [Header("起動に必要な骨の量")]

    [Tooltip("起動に必要な骨数")]
    [SerializeField]
    [Range(0, 60)]
    private int requiredBoneCount = 30;

    [Header("感圧板で起動する対象")]

    [SerializeField]
    private List<MonoBehaviour> targets = new();

    private PressurePlateMovement plateMovement;

    private PressurePlateController plateController;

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
        plateController = GetComponent<PressurePlateController>();
    }

    //=====================================================================
    // 更新処理
    //=====================================================================

    private void Update()
    {
        if(!CanInteract())
        {
            isActivated = false;
            return;
        }

        if(isActivated) { return; }

        Interact();
    }

    //=====================================================================
    // インタラクト可能判定
    //=====================================================================

    protected bool CanInteract()
    {
        if(!plateController.IsPressed) { return false; }

        if(InventoryManager.Instance == null) { return false; }

        // 骨の所持数が必要数以上かどうかを判定
        return InventoryManager.Instance.BoneCount >= requiredBoneCount;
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

    //=====================================================================
    // エディター上の値チェック
    //=====================================================================

    private void OnValidate()
    {
        // requiredBoneCountの値を0から60の範囲に制限
        requiredBoneCount = Mathf.Clamp(requiredBoneCount, 0, 60);
    }
}
