
using Assets.Script.CameraSystem.State;
using System.Runtime.CompilerServices;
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

        [Header("カメラの設定")]
        [SerializeField]
        private Transform player;

        [SerializeField]
        private float followSpeed = 5.0f;

        [SerializeField]
        private Vector2 offset = new Vector2(2.0f, 0);

        [Header("カメラの移動範囲")]
        [SerializeField]
        private CameraBounds cameraBounds;

        private Camera mainCamera;
        private ICameraState currentCamera;

        //============================================
        // プロパティ
        //============================================

        public Camera MainCamera => mainCamera;

        public Transform Player => player;

        public float FollowSpeed => followSpeed;

        public Vector2 Offset => offset;

        public CameraBounds Bounds => cameraBounds;

        //============================================
        // 関数
        //============================================

        private void Awake()
        {
            mainCamera = Camera.main;

            if(mainCamera == null)
            {
                Debug.LogError("メインカメラが見つかりませんでした。");
                enabled = false;
            }
        }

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

        /// <summary>
        /// カメラの移動範囲を変更する
        /// </summary>
        /// <param name="bounds"></param>
        public void SetBounds(CameraBounds bounds)
        {
            cameraBounds = bounds;
        }
    }
}