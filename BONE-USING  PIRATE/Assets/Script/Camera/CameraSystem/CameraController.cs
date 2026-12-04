
using UnityEngine;

namespace Assets.Script.CameraSystem
{
    /// <summary>
    /// カメラを管理するクラス
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        //============================================
        // 変数
        //============================================

        [Header("Camera Settings")]
        [SerializeField]
        private Transform player;

        [SerializeField]
        private bool canFollowPlayer = true;

        [SerializeField]
        private float followSpeed = 5.0f;

        [SerializeField]
        private Vector2 offset = Vector2.zero;

        private ICameraState currentCamera;

        //============================================
        // プロパティ
        //============================================

        public Transform CameraTransform => transform;

        public Transform Player => player;

        public float FollowSpeed => followSpeed;

        public Vector2 Offset => offset;

        //============================================
        // 関数
        //============================================

        private void Start()
        {
            ChangeState(new CameraFollowState());
        }

        private void LateUpdate()
        {
            currentCamera?.Update(Time.deltaTime);
        }

        /// <summary>
        /// カメラの状態変更
        /// </summary>
        /// <param name="newState">次の変更状態</param>
        public void ChangeState(ICameraState newState)
        {
            if(newState == null) return;

            currentCamera?.Exit();

            currentCamera = newState;

            currentCamera?.Enter(this);
        }

        /// <summary>
        /// プレイヤーを追尾するカメラに切り替わる
        /// </summary>
        public void SetFollowCamera()
        {
            ChangeState(new CameraFollowState());
        }

        /// <summary>
        /// 固定カメラに切り替える
        /// </summary>
        public void SetFixedCamera(Vector2 position)
        {
            ChangeState(new CameraFixedState(position));
        }
    }
}