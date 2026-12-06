using UnityEngine;
using UnityEngine.InputSystem.XR;

namespace Assets.Script.CameraSystem.State
{
    /// <summary>
    /// Playerに追従するカメラの状態を表すクラス
    /// </summary>
    public class CameraFollowState : ICameraState
    {
        //============================================
        // 変数
        //============================================
  
        private CameraController controller;

        //============================================
        // 関数
        //============================================

        /// <summary>
        /// 追跡開始時の処理
        /// </summary>
        /// <param name="controller"></param>
        public void Enter(CameraController controller)
        {
            this.controller = controller;
        }

        /// <summary>
        /// 
        /// </summary>
        public void Update(float deltaTime)
        {
            if(!CheckCanFollowPlayer()) return;

            FollowPlayer(deltaTime);
        }

        /// <summary>
        /// この関数は
        /// </summary>
        public void Exit()
        {
           controller = null;
        }

        /// <summary>
        /// プレイヤーを追尾できるか確認
        /// </summary>
        private bool CheckCanFollowPlayer()
        {
            return controller != null &&
                controller.Player != null;
        }

        /// <summary>
        /// プレイヤーを追尾
        /// </summary>
        private void FollowPlayer(float deltaTime)
        {
            Transform cameraTransform = controller.MainCamera.transform;

            Vector3 currentPos = cameraTransform.position;
            Vector3 targetPos = controller.Player.position + (Vector3)controller.Offset;

            if(controller.Bounds != null)
            {
                targetPos = controller.Bounds.ClampPosition
                (
                    targetPos,
                    controller.MainCamera
                );
            }

            // z座標は現在の値を維持
            targetPos.z = currentPos.z;

            // 線形保管でカメラを追尾
            cameraTransform.position = Vector3.Lerp
            (
                currentPos,
                targetPos,
                controller.FollowSpeed * deltaTime
            );
        }
    }
}