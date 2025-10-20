using System;
using UnityEngine;

namespace InputSystem {

    public sealed class MoveInputProvider : IDisposable {
        public Vector3 CurrentValue { get; private set; }

        private readonly IInputController _inputController;

        public MoveInputProvider(IInputController inputController) {
            _inputController = inputController;
            _inputController.PositionsValueChanged += OnInputValueChanged;
        }

        private void OnInputValueChanged(Vector3 inputValue) {
            CurrentValue = inputValue;
        }

        public void Dispose() {
            _inputController.PositionsValueChanged -= OnInputValueChanged;
        }
    }
}

