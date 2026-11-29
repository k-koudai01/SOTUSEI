/*********************************************************************/
// * \file   PressurePlateController.cs
// * \brief  感圧板の制御クラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// 感圧板を調べたときの個別処理クラス
/// </summary>
[RequireComponent(typeof(PressurePlateMovement))]
public class PressurePlateInteraction : Interactable
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [Header("起動に必要な感圧板の震度")]
    [SerializeField]
    private float pressDepth = 0.1f;

    private PressurePlateMovement plateMovement;

    private bool isActivated = false;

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

    protected override bool CanInteract()
    {
        return plateMovement.CurrentPressed >= pressDepth;
    }

    //=====================================================================
    // インタラクト処理
    //=====================================================================

    protected override void Interact()
    {
        Debug.Log("感圧板が起動しました");

        isActivated = true;
    }
}
