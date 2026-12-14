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

    [Header("弾による起動設定")]

    [SerializeField]
    private string bulletTag = "Bullet";

    [Tooltip("弾のレイヤー")]
    [SerializeField]
    private LayerMask bulletLayer;

    private SwitchController switchController;

    //=====================================================================
    // 初期化
    //=====================================================================

    private void Awake()
    {
        switchController = GetComponent<SwitchController>();
    }

    //=====================================================================
    // トリガー処理
    //=====================================================================

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);

        //Debug.Log("衝突");

        if(!other.CompareTag(bulletTag)) { return; }

        //Debug.Log("タグ条件クリア");

        // ビット演算でレイヤーが一致するか確認
        int otherLayerMask = 1 << other.gameObject.layer;
        if((bulletLayer.value & otherLayerMask) == 0) { return; }

        //Debug.Log("レイヤー条件クリア");

        // 条件に合う弾が当たったので起動する
        Interact();
    }

    //=====================================================================
    // インタラクト処理
    //=====================================================================

    protected override void Interact()
    {
        Debug.Log("スイッチが起動しました。");

        switchController.Activate();
    }
}
