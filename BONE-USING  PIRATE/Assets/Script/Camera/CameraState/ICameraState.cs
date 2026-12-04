namespace Assets.Script.CameraSystem.State
{
    /// <summary>
    /// カメラの状態を表すインターフェース
    /// </summary>
    public interface ICameraState
    {
        /// <summary>
        /// 状態に入るときに呼び出される関数
        /// </summary>
        /// <param name="controller"></param>
        void Enter(CameraController controller);

        /// <summary>
        /// 状態ごとの更新処理
        /// </summary>
        void Update(float deltaTime);

        /// <summary>
        /// 状態から抜けるときに呼び出される
        /// </summary>
        void Exit();
    }
}