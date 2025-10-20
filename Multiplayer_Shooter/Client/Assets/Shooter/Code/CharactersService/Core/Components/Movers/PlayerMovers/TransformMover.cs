using InputSystem;

namespace CharactersService {

    public sealed class TransformMover : PlayerMover, ICharacterUpdateComponent {
        public TransformMover(MoveInputProvider inputProvider, float moveSpeed) : base(inputProvider, moveSpeed) { }

        public void Tick(float deltaTime) {
            var velocity = InputProvider.CurrentValue * (MoveSpeed * deltaTime);
            CharacterTransform.position += velocity;

            SetInfo(CharacterTransform.position, velocity);
        }
    }
}

