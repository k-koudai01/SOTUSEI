using UnityEngine;

namespace Assets.Script.CameraSystem
{
    /// <summary>
    /// カメラの移動範囲を制限するクラス
    /// </summary>
    public class CameraBounds : MonoBehaviour
    {
        //============================
        // 変数
        //============================
        [Header("Bounds Settings")]
        [SerializeField]
        private BoxCollider2D boundsCollider;

        [Header("Follow Axis")]
        [SerializeField]
        private bool followX = true;
        [SerializeField]
        private bool followY = true;

        //============================
        // プロパティ
        //============================
        public bool FollowX => followX;
        public bool FollowY => followY;

        //============================
        // 関数
        //============================

        public Vector3 ClampPosition(Vector3 targetPosition, Camera camera)
        {
            
        }


    }
}