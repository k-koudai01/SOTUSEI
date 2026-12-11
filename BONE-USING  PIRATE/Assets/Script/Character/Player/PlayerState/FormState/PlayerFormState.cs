using UnityEngine;

namespace Assets.Script.Character.Player.PlayerState.FormState
{
    public abstract class PlayerFormState
    {
        // =====================================================================
        // 変数
        // =====================================================================

        // readonly = 初期化後に別のインスタンスを再代入できない
        protected readonly PlayerFormStateMachine formMachine;

        // =====================================================================
        // 関数
        // =====================================================================
        
        protected PlayerFormState(PlayerFormStateMachine formMachine)
        {
            this.formMachine = formMachine;
        }

        public abstract void Enter();
        public virtual void Exit() { }

    }
}
