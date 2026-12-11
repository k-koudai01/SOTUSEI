using Assets.Script.Character.Player.PlayerSystem;
using UnityEngine;

namespace Assets.Script.Character.Player.PlayerState.FormState
{
    public class PlayerFormStateMachine : PlayerBase
    {
        //=====================================================================
        // 変数
        //=====================================================================

        [Header("見た目")]
        [SerializeField]
        private GameObject bodyVisual;
        [SerializeField] 
        private GameObject headOnlyVisual;

        [Header("当たり判定")]
        [SerializeField]
        private Collider2D bodyCollider;
        [SerializeField]
        private Collider2D headCollider;

        private PlayerState currentState;

        public PlayerFormState BodyState     { get; private set; }
        public PlayerFormState HeadOnlyState { get; private set; }

        //=====================================================================
        // 関数
        //=====================================================================

        private void Awake()
        {
            // ここにステートの生成
        }

        private void Start()
        {
            
        }

        //public void ChangeState(PlayerFormState newState)
        //{
        //    if(newState == null || currentState == newState)
        //    {
        //        return;
        //    }

        //    currentState?.Exit();
        //    currentState = newState;
        //    currentState.Enter();
        //}

    }
}
