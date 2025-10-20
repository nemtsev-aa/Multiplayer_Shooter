using InputSystem;
using UnityEngine;

namespace CharactersService {

    public sealed class RigidbodyMover : PlayerMover, ICharacterFixedUpdateComponent {
        private Rigidbody _rigidbody;

        public RigidbodyMover(MoveInputProvider inputProvider, float moveSpeed) : base(inputProvider, moveSpeed) { }

        public override void Init(Character character) {
            base.Init(character);

            _rigidbody = character.GetComponent<Rigidbody>();
        }

        public void Tick() {

            if (InputProvider.CurrentValue == Vector3.zero)
                return;

            var verticalOffset = CharacterTransform.forward * InputProvider.CurrentValue.z;
            var horizontalOffset = CharacterTransform.right * InputProvider.CurrentValue.x;

            Vector3 velocity = (verticalOffset + horizontalOffset).normalized * MoveSpeed;
            _rigidbody.linearVelocity = velocity;

            SetInfo(_rigidbody.position, _rigidbody.linearVelocity);
        }
    }
}

