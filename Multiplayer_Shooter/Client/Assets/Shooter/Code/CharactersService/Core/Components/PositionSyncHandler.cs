using Colyseus.Schema;
using Multiplayer;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CharactersService {

    public sealed class PositionSyncHandler : IDisposable {
        public const int INTERVALS_COUNT = 5;

        private readonly IMover _mover;
        private float _lastReceiveTime = 0f;
        private Queue<float> _receiveTimeIntervals = new Queue<float>();
        private float AverageInterval => _receiveTimeIntervals.Average();

        public PositionSyncHandler(IMover mover) {
            _mover = mover;
        }

        public void SyncPositions(List<DataChange> changes) {
            SaveReceiveTime();

            Vector3 newPosition = _mover.PositionProvider.CurrentPosition;
            Vector3 newVelocity = _mover.PositionProvider.Velocity;

            foreach (var dataChange in changes) {

                switch (dataChange.Field) {
                    case string p when p == MoveParList.PositionX:
                        newPosition.x = (float)dataChange.Value;
                        break;
                    case string p when p == MoveParList.PositionY:
                        newPosition.y = (float)dataChange.Value;
                        break;
                    case string p when p == MoveParList.PositionZ:
                        newPosition.z = (float)dataChange.Value;
                        break;
                    case string v when v == MoveParList.VelocityX:
                        newVelocity.x = (float)dataChange.Value;
                        break;
                    case string v when v == MoveParList.VelocityY:
                        newVelocity.y = (float)dataChange.Value;
                        break;
                    case string v when v == MoveParList.VelocityZ:
                        newVelocity.z = (float)dataChange.Value;
                        break;
                }
            }

            _mover.SetInfo(newPosition, newVelocity, AverageInterval);
        }

        private void SaveReceiveTime() {
            float interval = Time.time - _lastReceiveTime;
            _lastReceiveTime = Time.time;

            _receiveTimeIntervals.Enqueue(interval);

            if (_receiveTimeIntervals.Count > INTERVALS_COUNT)
                _receiveTimeIntervals.Dequeue();
        }

        public void Dispose() {
            _receiveTimeIntervals.Clear();
            _lastReceiveTime = 0;
        }
    }
}

