using System.Collections;
using UnityEngine;

namespace Assets.Script.Camera
{
    /// <summary>
    /// カメラの状態を表すインターフェース
    /// </summary>
    public interface ICameraState
    {
        void Enter();
        void Update();
        void Exit();
    }
}