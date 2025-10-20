using InputSystem;
using System;
using UnityEngine;

namespace CharactersService {
    public abstract class PlayerMover : Mover, IPlayerMover {
        public event Action StateChanged;

        protected readonly MoveInputProvider InputProvider;
        protected readonly float MoveSpeed = 2f;

        public PlayerMover(MoveInputProvider inputProvider, float moveSpeed) {
            InputProvider = inputProvider;
            MoveSpeed = moveSpeed;
        }

        public override void SetInfo(Vector3 position, Vector3 velocity, float averageInterval = 0f) {
            base.SetInfo(position, velocity);
            
            StateChanged?.Invoke();
        }
    }
}

