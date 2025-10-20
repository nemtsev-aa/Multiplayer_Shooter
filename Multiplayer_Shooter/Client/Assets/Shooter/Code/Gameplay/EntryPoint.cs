using CharactersService;
using Cysharp.Threading.Tasks;
using InputSystem;
using Multiplayer;
using UnityEngine;

namespace Gameplay {
    public sealed class EntryPoint : MonoBehaviour {
        [SerializeField] private MultiplayerManager _multiplayerManager;
        [SerializeField] private CharacterFactory _characterFactory;
        [Space, SerializeField] private InputController _inputController;

        private CharacterSpawner _characterSpawner;
        private PositionObserver _playerPositionObserver;

        private async void Start() {
            MultiplayerServiceInit();

            await CreateCharactersAsync();
            await PlayerInitAsync();
        }

        private void MultiplayerServiceInit() {
            _multiplayerManager.Init();
        }

        private async UniTask CreateCharactersAsync() {

            while (_multiplayerManager.Room == null) {
                await UniTask.Yield();
            }

            _characterSpawner = new CharacterSpawner(_characterFactory, _multiplayerManager.Room);
        }

        private async UniTask PlayerInitAsync() {

            while (_characterSpawner.CurrentPlayerObject == null) {
                await UniTask.Yield();
            }

            var currentPlayerObject = _characterSpawner.CurrentPlayerObject;
            var inputProvider = new MoveInputProvider(_inputController);
            currentPlayerObject.SetInputProvider(inputProvider);
            currentPlayerObject.Init();

            _playerPositionObserver = new PositionObserver(_multiplayerManager, currentPlayerObject.Mover);
        }

        private void OnDestroy() {
            _characterSpawner?.Dispose();
            _playerPositionObserver?.Dispose();
        }
    }
}
