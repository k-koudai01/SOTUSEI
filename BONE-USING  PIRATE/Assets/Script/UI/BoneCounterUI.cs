/*********************************************************************/
// * \file   BoneCounterUI.cs
// * \brief  骨の所持数を表示するUIクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 骨の所持数を表示するUIクラス
/// </summary>
public class BoneCounterUI : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [Header("テキストUIの設定")]

    [SerializeField]
    private Text boneCountText;

    [Header("インベントリマネージャーの設定")]

    [SerializeField]
    private InventoryManager inventoryManager;

    private int boneCount = 0;

    //=====================================================================
    // 初期化
    //=====================================================================

    private void Start()
    {
        if(inventoryManager == null)
        {
            Debug.LogError($"{name}にInventoryManagerが設定されていません。");
            return;
        }

        // 初期の骨の所持数をUIに反映
        UpdateBoneCountUI();
    }

    //=====================================================================
    // 更新処理
    //=====================================================================

    private void Update()
    {
        if(inventoryManager == null) { return; }

        // 骨の所持数を更新
        UpdateBoneCountUI();

        // 骨の所持数に応じてUIの色を変更
        ChangeColorBoneCount();
    }

    //=====================================================================
    // 骨の所持数を更新する関数
    //=====================================================================

    private void UpdateBoneCountUI()
    {
        int currentBoneCount = inventoryManager.BoneCount;
        if(currentBoneCount != boneCount)
        {
            boneCount = currentBoneCount;

            // 所持数をUIに反映
            boneCountText.text = boneCount.ToString();
        }
    }

    //=====================================================================
    // 骨の所持数に応じてUIの色を変更する関数
    //=====================================================================

    private void ChangeColorBoneCount()
    {
        if(boneCount >= inventoryManager.MaxBoneCount)
        {
            // 骨の所持数が最大値に達した場合、UIの色を変更
            boneCountText.color = Color.yellow;
        }
        else
        {
            // それ以外は通常の色に変更
            boneCountText.color = Color.white;
        }
    }
}
