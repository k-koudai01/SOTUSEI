using UnityEngine;

namespace Assets.Script.CameraSystem.State
{
    /// <summary>
    /// 固定カメラの状態
    /// </summary>
    public class CameraFixedState : ICameraState
    {
        //============================================
        // 変数
        //============================================

        private CameraController controller;

        private Vector2 fixedPosition;

        //============================================
        // コンストラクタ
        //============================================
        
        public CameraFixedState(Vector2 fixedPos)
        {
            this.fixedPosition = fixedPos;
        }

        //============================================
        // 関数
        //============================================

        public void Enter(CameraController controller)
        {
            this.controller = controller;   
            SetFixedPosition();
        }

        public void Update(float deltaTime)
        {
          
        }

        public void Exit()
        {
            controller = null;
        }

        private void SetFixedPosition()
        {
            Transform cameraTransform = controller.MainCamera.transform;
            Vector3 currentPosition =
                cameraTransform.position;

            cameraTransform.position = new Vector3
            (
                fixedPosition.x,
                fixedPosition.y,
                currentPosition.z
            );
        }
    }
}