using System;
using UnityEngine;

namespace InputSystem {

    public sealed class InputController : MonoBehaviour, IInputController {
        public const string HORIZONTAL = "Horizontal";
        public const string VERTICAL = "Vertical";

        public event Action<Vector3> PositionsValueChanged;

        public bool IsPause { get; private set; }

        public void SetPause(bool status) {
            IsPause = status;
        }

        public void Update() {

            if (IsPause == true)
                return;

            var hInput = Input.GetAxisRaw(HORIZONTAL);
            var vInput = Input.GetAxisRaw(VERTICAL);

            var currentValue = new Vector3(hInput, 0, vInput);
            PositionsValueChanged?.Invoke(currentValue);
        }
    }
}

