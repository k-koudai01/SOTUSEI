/*********************************************************************/
// * \file   BoneBullet.cs
// * \brief  骨弾クラス
// * \author 石森虹大
/*********************************************************************/

using System;
using UnityEngine;

namespace Assets.Script.Bullet
{
    /// <summary>
    /// 骨弾クラス
    /// </summary>
    public class BoneBullet : BulletBase
    {
        //====================================================================================
        // 変数
        //====================================================================================

        [Header("重力の設定")]
        [SerializeField]
        private float gravityDelay = 0.2f;

        [SerializeField]
        private float gravityScale = 1.0f;

        private float gravityTimer;

        private bool isGravityEnabled; // 重力が有効かどうか

        [Header("回転設定")]
        [SerializeField]
        private Transform boneVisual; 
        [SerializeField]
        private float rotationSpeed = 360.0f; // 回転速度
        private float rotationDirection = 1.0f; // 回転方向 1: 時計回り, -1: 反時計回り
        private bool isRotationStopped;

        [Header("Colliderの設定")]
        [SerializeField]
        private Collider2D projectCollider; // 骨弾の当たり判定用コライダー

        [SerializeField]
        private Collider2D pickupTrigger;  // プレイヤーが骨を拾うためのコライダー

        private bool canBeCollected = false; // 骨を拾えるかどうか

        /// <summary>
        /// 骨が回収されたときに通知するイベント
        /// </summary>
        public event Action<BoneBullet> Collected;

        //====================================================================================
        // 関数
        //====================================================================================

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            UpdateRotation();
        }

        private void FixedUpdate()
        {
            UpdateGravity();
        }

        /// <summary>
        /// 重力の更新処理
        /// </summary>>
        private void UpdateGravity()
        {
            if(isGravityEnabled) return;

            gravityTimer += Time.deltaTime;

            // 重力が有効になるまでの時間が経過していない場合は処理を終了
            if(gravityTimer < gravityDelay) return;

            rb.gravityScale  = gravityScale;
            isGravityEnabled = true;
        }

        //====================================================================================
        // 発射関数
        //====================================================================================

        /// <summary>
        /// 骨弾の発射処理
        /// </summary>
        /// <param name="direction">弾の移動方向</param>
        /// <param name="speed">弾の移動速度</param>
        public override void Initialize(Vector2 direction, float speed)
        {
            if(direction.sqrMagnitude <= 0.0001f) return;

            isRotationStopped = false;
            canBeCollected = false;

            // コライダーの状態を初期化
            if(projectCollider != null)
            {
                projectCollider.enabled = true;
            }
            if(pickupTrigger != null)
            {
                pickupTrigger.enabled = false;
            }

            // 重力の状態を初期化
            gravityTimer = 0.0f;

            if(gravityDelay <= 0.0f)
            {
                isGravityEnabled = true;
                rb.gravityScale = gravityScale;
            }
            else
            {
                // 一定時間たったら重力を無効化
                isGravityEnabled = false;
                rb.gravityScale = 0.0f;
            }

            // 基底クラスの発射処理を利用
            base.Initialize(direction, speed);
        }

        //====================================================================================
        // 回転関数
        //====================================================================================

        /// <summary>
        /// 骨の見た目を回転させる
        /// </summary>
        private void UpdateRotation()
        {
            if(isRotationStopped || boneVisual == null) return;

            boneVisual.Rotate
            (
                0.0f,
                0.0f,
                rotationSpeed * rotationDirection * Time.deltaTime // 一秒でrotationSpeed度回転するように計算
            );
        }

        /// <summary>
        /// 骨の回転方向を設定する
        /// </summary>
        /// <param name="direction">プレイヤーの向き</param>
        public void SetRotationDirection(float direction)
        {
            // 右向きなら時計回り、左向きなら反時計回り
            rotationDirection = -Mathf.Sign(direction);
        }

        //====================================================================================
        // 衝突関数
        //====================================================================================

        /// <summary>
        /// オブジェクトに衝突したとき
        /// </summary>
        /// <param name="collision"></param>
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(collision.transform.root.CompareTag("Player"))
            {
                return;
            }

            // すでに停止済みなら処理しない
            if(isRotationStopped)
            {
                return;
            }

            Debug.Log("衝突した相手：" + collision.gameObject.name);

            isRotationStopped = true;
            canBeCollected = true;

            // 投げている間のColliderを無効化
            if(projectCollider != null)
            {
                projectCollider.enabled = false;
            }

            // 回収用Triggerを有効化
            if(pickupTrigger != null)
            {
                pickupTrigger.enabled = true;
            }

            Debug.Log("骨回収可能！！");
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(!canBeCollected) return;

            // プレイヤーが骨を回収した場合の処理
            if(!collision.CompareTag("Player"))
            {
                return;
            }

            canBeCollected = false;

            if(pickupTrigger != null)
            {
                pickupTrigger.enabled = false;
            }

            // 骨が回収されたことを通知
            Collected?.Invoke(this);
        }
    }
}