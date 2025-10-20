using InputSystem;
using UnityEngine;

namespace CharactersService {

    public sealed class PlayerCharacter : Character {
        public IPlayerMover Mover { get; private set; }

        [SerializeField] private MoverTypes _moverType;
        [SerializeField] private float _moveSpeed = 2f;

        private MoveInputProvider _moveInputHandler;

        public void SetInputProvider(MoveInputProvider inputHandler) {
            _moveInputHandler = inputHandler;
        }

        protected override void InitComponents() {
            InitMover();
        }

        protected override bool GetUpdateCondition() {

            if (IsInit == false)
                return false;

            if (_moveInputHandler.CurrentValue == Vector3.zero)
                return false;

            return true;
        }

        private void InitMover() {

            switch (_moverType) {
                case MoverTypes.RigidBody:
                    RigidbodyMover rigidbodyMover = new RigidbodyMover(_moveInputHandler, _moveSpeed);
                    Mover = rigidbodyMover;
                    
                    var fixedUpdateComponent = (ICharacterFixedUpdateComponent)Mover;
                    FixedUpdateComponents.Add(fixedUpdateComponent);

                    break;
                case MoverTypes.Transform:
                    TransformMover transformMover = new TransformMover(_moveInputHandler, _moveSpeed);
                    Mover = transformMover;

                    var updateComponent = (ICharacterUpdateComponent)Mover;
                    UpdateComponents.Add(updateComponent);

                    break;
                default:
                    break;
            }

            Mover.Init(this);
        }
    }
}
