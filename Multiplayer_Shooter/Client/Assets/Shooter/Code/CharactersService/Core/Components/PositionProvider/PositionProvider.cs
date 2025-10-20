using UnityEngine;

namespace CharactersService {
    public sealed class PositionProvider : IPositionProvider {
        public Vector3 CurrentPosition { get; private set; }
        public Vector3 TargetPosition { get; private set; }
        public Vector3 Velocity { get; private set; }
        public float AverageInterval { get; private set; }

        public void SetCurrentPosition(Vector3 position) {
            CurrentPosition = position;
        }

        public void SetTargetPosition(Vector3 position) {
            TargetPosition = position;
        }

        public void SetVelocity(Vector3 velocity) {
            Velocity = velocity;
        }

        public void SetAverageInterval(float averageInterval) {
            AverageInterval = averageInterval;
        }
    }
}
