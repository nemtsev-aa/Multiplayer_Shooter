using UnityEngine;

namespace CharactersService {

    public interface IPositionProvider {
        Vector3 CurrentPosition { get; }
        Vector3 TargetPosition { get; }
        Vector3 Velocity { get; }
        float AverageInterval { get; }

        void SetCurrentPosition(Vector3 position);
        void SetTargetPosition(Vector3 position);
        void SetVelocity(Vector3 velocity);
        void SetAverageInterval(float averageInterval);
    }
}
