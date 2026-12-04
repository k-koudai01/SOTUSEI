/*********************************************************************/
// * \file   EnemyMovement.cs
// * \brief  敵の移動を制御するクラス
// *
// * \author 成田悠真
/*********************************************************************/

using UnityEngine;

/// <summary>
/// 敵の移動を制御するクラス
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    //=====================================================================
    // 変数宣言
    //=====================================================================

    [Header("移動設定")]

    [SerializeField]
    private float moveSpeed = 2.0f;

    [SerializeField]
    private float stoppingDistance = 0.025f;

    private Rigidbody2D rb;

    private float moveDirection;

    //=====================================================================
    // プロパティ
    //=====================================================================

    public float StoppingDistance => stoppingDistance;

    //=====================================================================
    // 初期化
    //=====================================================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //=====================================================================
    // 更新処理
    //=====================================================================

    private void FixedUpdate()
    {
        rb.linearVelocity = 
            new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
    }

    //=====================================================================
    // 移動処理
    //=====================================================================

    public void MoveTo(Vector2 position)
    {
        float directionX = position.x - rb.position.x;

        // 方向がほぼゼロの場合は停止する
        if(Mathf.Abs(directionX) < stoppingDistance)
        {
            Stop();
            return;
        }
        moveDirection = Mathf.Sign(directionX);

        // 移動方向に応じてスプライトの向きを変更する
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * moveDirection;
        transform.localScale = scale;
    }

    //=====================================================================
    // 停止処理
    //=====================================================================

    public void Stop()
    {
        moveDirection = 0.0f;
    }
}