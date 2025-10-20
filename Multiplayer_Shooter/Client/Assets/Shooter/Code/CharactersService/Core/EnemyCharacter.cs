using System.Collections.Generic;
using Colyseus.Schema;
using UnityEngine;

namespace CharactersService {

    public sealed class EnemyCharacter : Character {
        public IMover Mover { get; private set; }

        [SerializeField] private float _moveSpeed = 2f;

        private PositionSyncHandler _positionSyncHandler;
        
        public override void Init() {
            base.Init();

            Mover.PositionProvider.SetCurrentPosition(transform.position);
        }

        public void OnChange(List<DataChange> changes) {
            _positionSyncHandler.SyncPositions(changes);
        }

        protected override void InitComponents() {
            InitMover();

            _positionSyncHandler = new PositionSyncHandler(Mover);
        }

        protected override bool GetUpdateCondition() {

            if (IsInit == false)
                return false;

            return true;
        }

        private void InitMover() {
            NetworkMover networkMover = new NetworkMover();
            var updateComponent = (ICharacterUpdateComponent)networkMover;
            UpdateComponents.Add(updateComponent);

            Mover = networkMover;
            Mover.Init(this);
        }
    }
}
