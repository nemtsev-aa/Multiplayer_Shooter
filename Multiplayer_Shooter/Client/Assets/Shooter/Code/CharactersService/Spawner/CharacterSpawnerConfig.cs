using System;
using UnityEngine;

namespace CharactersService {

    [Serializable]
    public sealed class CharacterSpawnerConfig {
        [field: SerializeField] public PlayerCharacter PlayerPrefab { get; private set; }
        [field: SerializeField] public EnemyCharacter EnemyPrefab { get; private set; }
    }
}