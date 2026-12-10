/*********************************************************************/
// * \file   PlayerBoneThrow.cs
// * \brief  骨を投げる処理
// *
// * \author 石森虹大
/*********************************************************************/

using Assets.Script.Bullet;
using Assets.Script.System.Pool;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

namespace Assets.Script.Character.Player.PlayerSystem
{
    /// <summary>
    /// 骨を投げる処理
    /// </summary>
    public class PlayerBoneThrow : MonoBehaviour
    {
        //====================================================================================
        // 変数
        //====================================================================================

        [Header("骨の設定")]
        [SerializeField]
        private Transform throwPoint;

        [SerializeField]
        private float throwSpeed = 10.0f;

        [Header("骨の取得数")]
        [SerializeField]
        [Min(0)]
        private int maxBoneCount = 30;

        private int remainingBoneCount; // 現在の骨の残り数(remaining: 残っている)

        [Header("参照")]
        [SerializeField]
        private BonePool bonePool;

        private PlayerAim playerAim;
        private PlayerInput playerInput;
        private PlayerMovement playerMovement;

        //====================================================================================
        // プロパティ
        //====================================================================================

        /// <summary>
        /// 現在投げられる骨の本数
        /// </summary>
        public int RemainingBoneCount => remainingBoneCount;

        //====================================================================================
        // 関数
        //====================================================================================

        private void Awake()
        {
            playerAim = GetComponent<PlayerAim>();
            playerInput = GetComponent<PlayerInput>();
            playerMovement = GetComponent<PlayerMovement>();

            remainingBoneCount = maxBoneCount;

            if(playerAim == null)
            {
                Debug.LogError("PlayerAimが見つかりません。");
            }

            if(playerInput == null)
            {
                Debug.LogError("PlayerInputが見つかりません。");
            }

            if(playerMovement == null)
            {
                Debug.LogError("PlayerMovementが見つかりません。");
            }

            if(bonePool == null)
            {
                Debug.LogError("BonePoolが設定されていません。");
            }

            if(throwPoint == null)
            {
                Debug.LogError("ThrowPointが設定されていません。");
            }
        }

        private void Update()
        {
            // 骨を投げる入力を確認
            if(playerInput != null &&
                playerInput.GetBoneThrowInput())
            {
                ThrowBone();
            }
        }

        /// <summary>
        /// 骨を投げる処理 
        /// </summary>
        public void ThrowBone()
        {
            if(bonePool == null || throwPoint == null || playerAim == null)
            {
                Debug.LogError("骨を投げるための設定が不十分です。");
                return;
            }

            if(remainingBoneCount <= 0)
            {
                Debug.Log("投げる骨がありません！回収してください。");
                return;
            }

            Vector2 direction = playerAim.GetAimDirection();

            if(direction.sqrMagnitude <= 0.0001f) return;

            BoneBullet bone = bonePool.GetObject
            (
                throwPoint.position,
                Quaternion.identity
            );

            if(bone == null) return;

            bone.Collected += OnBoneCollected;
            remainingBoneCount--;

            bone.SetRotationDirection(playerMovement.FacingDirection);
            // 骨弾を発射
            bone.Initialize(direction, throwSpeed);
        }


        /// <summary>
        /// 骨が回収されたときに、イベント購読を解除して残りの骨の数をプールへ返します。
        /// </summary>
        /// <param name="bone">回収された骨。</param>
        private void OnBoneCollected(BoneBullet bone)
        {
            if(bone == null) return;

            // イベントの購読を解除
            bone.Collected -= OnBoneCollected;

            // 骨の残り数を増やす
            // 最大値を超えないように制限
            remainingBoneCount = Mathf.Min(remainingBoneCount + 1, maxBoneCount);

            bonePool.ReleaseObject(bone);
            Debug.Log($"骨を回収しました。残り本数：{remainingBoneCount}");

        }
    }

    
}