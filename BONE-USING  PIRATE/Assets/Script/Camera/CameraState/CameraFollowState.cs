using UnityEngine;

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
        /// プレイヤーの追尾位置を取得
        /// </summary>
        private Vector3 GetTargetPosition()
        {
            Vector2 playerPos = controller.Player.position;
            Vector2 targetPos = playerPos + controller.Offset;

            return new Vector3(targetPos.x, targetPos.y, controller.CameraTransform.position.z);
        }

        /// <summary>
        /// プレイヤーを追尾
        /// </summary>
        private void FollowPlayer(float deltaTime)
        {
            Vector3 targetPos = GetTargetPosition();

            // カメラの位置を補間して追尾する
            // Lerp関数を使用して、現在のカメラ位置と目標位置の間を補間する
            controller.CameraTransform.position = Vector3.Lerp
            (
                controller.CameraTransform.position,
                targetPos,
                controller.FollowSpeed * deltaTime
            );
        }
    }
}