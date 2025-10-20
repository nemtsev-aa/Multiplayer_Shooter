using System;
using UnityEngine;

namespace InputSystem {
    public interface IInputController {
        event Action<Vector3> PositionsValueChanged;
        void Update();
    }
}

