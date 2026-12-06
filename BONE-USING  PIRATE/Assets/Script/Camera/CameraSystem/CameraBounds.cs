using UnityEngine;
using UnityEngine.UIElements;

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

        //============================
        // 関数
        //============================

        /// <summary>
        /// カメラが行ける範囲を制限する
        /// </summary>
        /// <param name="targetPosition"></param>
        /// <param name="camera"></param>
        /// <returns></returns>
        public Vector3 ClampPosition(Vector3 targetPosition, Camera camera)
        {
            if(boundsCollider == null || camera == null) return targetPosition;

            Bounds bounds = boundsCollider.bounds;

            // カメラの表示範囲を取得
            float halfHeight = camera.orthographicSize;
            float halfWidth = halfHeight * camera.aspect;

            // カメラの表示範囲を考慮して、カメラの位置を制限
            float minX = bounds.min.x + halfWidth;
            float maxX = bounds.max.x - halfWidth;

            float minY = bounds.min.y + halfHeight;
            float maxY = bounds.max.y - halfHeight;

            // X軸の制限
            if(minX > maxX)
            {
                targetPosition.x = bounds.center.x;
            }
            else
            {
                targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            }

            // Y軸の制限
            if(minY > maxY)
            {
                targetPosition.y = bounds.center.y;
            }
            else
            {
                targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
            }

            return targetPosition;
        }
    }
}