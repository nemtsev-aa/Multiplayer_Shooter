using UnityEngine;

namespace CharactersService {

    public interface IMover {
        IPositionProvider PositionProvider { get; }
        void Init(Character character);
        void SetInfo(Vector3 position, Vector3 velocity, float averageInterval);
        bool TryGetInfo(out Vector3 position, out Vector3 velocity);
    }
}

