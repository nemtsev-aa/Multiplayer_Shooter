using DG.Tweening;
using UnityEngine;

namespace CharactersService {

    public sealed class NetworkMover : Mover, ICharacterUpdateComponent {

        public void Tick(float deltaTime) {

            if (PositionProvider.Velocity.magnitude <= 0.1f) {
                CharacterTransform.position = PositionProvider.CurrentPosition;
                return;
            }

            float maxDistance = PositionProvider.Velocity.magnitude * deltaTime;
            
            //LerpMove(maxDistance);
            TowardsMove(maxDistance);
            //TweenMove(maxDistance);
        }

        private void LerpMove(float maxDistance) {

            CharacterTransform.position = Vector3.Lerp(
                CharacterTransform.position,
                PositionProvider.TargetPosition,
                maxDistance
            );
        }

        private void TowardsMove(float maxDistance) {
            
            CharacterTransform.position = Vector3.MoveTowards(
                CharacterTransform.position,
                PositionProvider.TargetPosition,
                maxDistance
            );
        }

        private void TweenMove(float maxDistance) {

            CharacterTransform.DOMove(PositionProvider.TargetPosition, PositionProvider.AverageInterval)
                              .SetEase(Ease.Linear);
        }
    }
}

