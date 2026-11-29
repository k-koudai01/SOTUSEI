using System.Collections;
using UnityEngine;

namespace Assets.Script.Camera
{
    /// <summary>
    /// カメラを管理するクラス
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        //============================================
        // 変数
        //============================================
        private ICameraState currentCamera;

        //============================================
        // 関数
        //============================================
        private void Update()
        {
            currentCamera?.Update();
        }

        public void ChangeState(ICameraState newState)
        {
            currentCamera?.Exit();

            currentCamera = newState;

            currentCamera?.Enter();
        }
    }
}