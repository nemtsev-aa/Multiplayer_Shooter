using CharactersService;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Multiplayer {

    public sealed class PositionObserver : PlayerStateObserver {
        private const string MESSAGE_KEY = "move";

        private readonly IPlayerMover _mover;
        private Dictionary<string, object> _positionData = new();

        public PositionObserver(MultiplayerManager manager, IPlayerMover mover) : base(manager) {
            _mover = mover;
            _mover.StateChanged += OnStateChanged;
        }

        private void OnStateChanged() {

            if (_mover.TryGetInfo(out Vector3 position, out Vector3 velocity) == false)
                throw new ArgumentNullException($"Invalid Position Info!");

            _positionData = new Dictionary<string, object>() {
                {MoveParList.PositionX, position.x },
                {MoveParList.PositionY, position.y },
                {MoveParList.PositionZ, position.z },
                {MoveParList.VelocityX, velocity.x },
                {MoveParList.VelocityY, velocity.y },
                {MoveParList.VelocityZ, velocity.z },
            };

            CreateMessage(MESSAGE_KEY, _positionData);

            Debug.Log($"[{string.Format("{0:f}", _positionData[MoveParList.PositionX])} : " +
                      $"{string.Format("{0:f}", _positionData[MoveParList.PositionY])} : " +
                      $"{string.Format("{0:f}", _positionData[MoveParList.PositionZ])} ]");

            _positionData.Clear();
        }

        public override void Dispose() {
            base.Dispose();

            _mover.StateChanged -= OnStateChanged;
        }
    }
}
