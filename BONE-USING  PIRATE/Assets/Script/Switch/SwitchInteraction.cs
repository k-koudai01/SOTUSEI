/*********************************************************************/
// * \file   SwitchInteraction.cs
// * \brief  スイッチを調べるためのクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// スイッチを調べたときの個別処理クラス
/// </summary>
[RequireComponent(typeof(SwitchController))]
public class SwitchInteraction : Interactable
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    private SwitchController switchController;

    //=====================================================================
    // 初期化


    private void Awake()
    {
        switchController = GetComponent<SwitchController>();
    }

    //=====================================================================
    // インタラクト処理
    //=====================================================================

    protected override void Interact()
    {
        switchController.Activate();
    }
}
