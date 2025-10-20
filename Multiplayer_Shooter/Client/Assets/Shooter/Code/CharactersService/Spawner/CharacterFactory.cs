using UnityEngine;

namespace CharactersService {

    [CreateAssetMenu(
        fileName = nameof(CharacterFactory),
        menuName = "Factories/" + nameof(CharacterFactory)
    )]
    public sealed class CharacterFactory : ScriptableObject {
        [SerializeField] private CharacterSpawnerConfig _config;

        public bool TryGetPlayer(out PlayerCharacter player) {

            if (_config.PlayerPrefab == null) {
                player = null;
                return false;
            }

            player = Instantiate(_config.PlayerPrefab);
            return true;
        }

        public bool TryGetEnemy(out EnemyCharacter enemy) {

            if (_config.PlayerPrefab == null) {
                enemy = null;
                return false;
            }

            enemy = Instantiate(_config.EnemyPrefab);
            return true;
        }
    }
}