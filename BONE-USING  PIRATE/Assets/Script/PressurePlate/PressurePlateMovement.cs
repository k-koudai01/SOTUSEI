/*********************************************************************/
// * \file   PressurePlateMovement.cs
// * \brief  感圧板の動きを制御するクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// 感圧板の動きを制御するクラス
/// </summary>
[RequireComponent(typeof(PressurePlateController))]
public class PressurePlateMovement : MonoBehaviour
{
    //=================================================================
    // 変数宣言
    //=================================================================

    [Header("感圧板の設定")]

    [Tooltip("感圧板のTransform")]
    [SerializeField]
    private Transform plate;

    [Header("押し込みの設定")]

    [Tooltip("感圧板が押し込まれる深さ")]
    [SerializeField]
    private float pressDepth = 0.15f;

    [SerializeField]
    private float pressSpeed = 5f;

    //=================================================================
    // 内部変数
    //=================================================================

    private Vector3 originalPosition;

    private Vector3 pressedPosition;

    private float currentPressed;

    private PressurePlateController plateController;

    //=================================================================
    // プロパティ
    //=================================================================

    public float PressDepth => pressDepth;

    public float CurrentPressed => currentPressed;

    //=================================================================
    // 初期化
    //=================================================================

    private void Start()
    {
        if(plate == null)
        {
            Debug.LogError("感圧板のTransformが設定されていません。");
            enabled = false;
            return;
        }

        plateController = GetComponent<PressurePlateController>();

        // 感圧板の初期位置と押された位置を計算
        originalPosition = plate.localPosition;
        pressedPosition = originalPosition + Vector3.down * pressDepth;
    }

    //=================================================================
    // 更新処理
    //=================================================================

    private void Update()
    {
        float weightRatio = GetBoneWeightRatio();

        Vector3 targetPosition = originalPosition;

        if(plateController.IsPressed)
        {
            // 感圧板が押されている場合、押し込みの深さに応じて感圧板の位置を計算
            targetPosition = Vector3.Lerp(
                originalPosition,
                pressedPosition,
                weightRatio
            );
        }

        // 感圧板の位置を滑らかに補間して更新
        plate.localPosition = Vector3.Lerp(
            plate.localPosition,
            targetPosition,
            Time.deltaTime * pressSpeed
        );

        currentPressed = originalPosition.y - plate.localPosition.y;
    }

    //=================================================================
    // 骨の重さ計算
    //=================================================================

    private float GetBoneWeightRatio()
    {
        if(InventoryManager.Instance == null) { return 0f; }

        int maxBoneCount = InventoryManager.Instance.MaxBoneCount;
        if(maxBoneCount <= 0) { return 0f; }

        // 骨の所持数に応じて0から1の範囲で比率を計算
        return Mathf.Clamp01(
            (float)InventoryManager.Instance.BoneCount / maxBoneCount
        );
    }
}
