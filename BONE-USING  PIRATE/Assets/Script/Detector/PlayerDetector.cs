/*********************************************************************/
// * \file   PlayerDetector.cs
// * \brief  プレイヤーを検知するクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// プレイヤーを検知するクラス
/// </summary>
public class PlayerDetector : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [Header("プレイヤー検知の設定")]

    [SerializeField]
    private float detectionRange = 10.0f;

    [Tooltip("プレイヤーのレイヤー")]
    [SerializeField]
    private LayerMask playerLayer;

    //=====================================================================
    // プレイヤー検知処理
    //=====================================================================

    public bool TryFindPlayer(out Transform player)
    {
        // プレイヤーのコライダーを検出
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRange,
            playerLayer);

        // 検出されたコライダーが存在する場合、最初のコライダーのTransformを返す
        foreach(Collider2D collider in colliders)
        {
            Transform current = collider.transform;

            while(current != null)
            {
                if(current.CompareTag("Player"))
                {
                    player = current;
                    return true;
                }

                current = current.parent;
            }
        }

        player = null;
        return false;
    }

    //=====================================================================
    // デバッグ用ギズモ描画
    //=====================================================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}