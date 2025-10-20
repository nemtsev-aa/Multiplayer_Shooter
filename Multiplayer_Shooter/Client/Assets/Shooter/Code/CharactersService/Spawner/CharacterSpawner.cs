using Colyseus;
using ColyseusGenerated;
using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CharactersService {

    public sealed class CharacterSpawner : IDisposable {
        public PlayerCharacter CurrentPlayerObject { get; private set; }

        private readonly CharacterFactory _factory;
        private readonly ColyseusRoom<State> _room;

        private Dictionary<Player, Character> _characters = new();

        public CharacterSpawner(CharacterFactory factory, ColyseusRoom<State> room) {
            _factory = factory;

            _room = room;
            _room.OnStateChange += OnChange;
        }

        private void OnChange(State state, bool isFirstState) {

            if (isFirstState == false)
                return;

            state.players.ForEach((key, player) => {

                if (key == _room.SessionId) {
                    CreatePlayer(player);
                    return;
                }
                
                CreateEnemy(key, player);
            });

            _room.State.players.OnAdd += CreateEnemy;
            _room.State.players.OnRemove += RemoveEnemy;
        }

        private void CreatePlayer(Player player) {

            if (_factory.TryGetPlayer(out var playerObject) == false)
                throw new ArgumentException("Invalid CharacterSpawner Configs!");

            _characters.Add(player, playerObject);

            CurrentPlayerObject = playerObject;
            SyncCharacterPosition(player, CurrentPlayerObject);
        }

        private void CreateEnemy(string key, Player player) {
            
            if (_factory.TryGetEnemy(out var enemyObject) == false)
                throw new ArgumentException("Invalid CharacterSpawner Configs!");

            _characters.Add(player, enemyObject);

            SyncCharacterPosition(player, enemyObject);
            enemyObject.Init();

            player.OnChange += enemyObject.OnChange;
        }

        private void RemoveEnemy(string key, Player player) {

            if (_characters.TryGetValue(player, out Character enemy) == false)
                return;

            var enemyObject = (EnemyCharacter)enemy;
            player.OnChange -= enemyObject.OnChange;

            Object.Destroy(enemyObject.gameObject);
        }

        private void SyncCharacterPosition(Player player, Character character) {
            var spawnPosition = new Vector3(player.pX, player.pY, player.pZ);
            character.transform.position = spawnPosition;
        }

        public void Dispose() {
            _room.OnStateChange -= OnChange;
        }
    }
}