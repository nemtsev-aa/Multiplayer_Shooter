using UnityEngine;

namespace CharactersService {

    public abstract class Mover : IMover {
        public IPositionProvider PositionProvider { get; private set; }

        protected Transform CharacterTransform;

        public virtual void Init(Character character) {
            CharacterTransform = character.transform;
            PositionProvider = new PositionProvider();
        }

        public virtual void SetInfo(Vector3 position, Vector3 velocity, float averageInterval = 0f) {
            PositionProvider.SetCurrentPosition(CharacterTransform.position);
            PositionProvider.SetTargetPosition(position);
            PositionProvider.SetVelocity(velocity);

            if (averageInterval > 0)
                PositionProvider.SetAverageInterval(averageInterval);
        }

        public bool TryGetInfo(out Vector3 position, out Vector3 velocity) {

            if (CharacterTransform == null) {
                position = Vector3.zero;
                velocity = Vector3.zero;
                return false;
            }

            position = PositionProvider.CurrentPosition;
            velocity = PositionProvider.Velocity;
            return true;
        }
    }
}

