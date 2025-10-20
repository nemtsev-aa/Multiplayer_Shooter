using Colyseus;
using ColyseusGenerated;
using System;
using UnityEngine;

namespace Multiplayer {

    public sealed class MultiplayerManager : ColyseusManager<MultiplayerManager> {
        private const string ROOM_KEY = "state_handler";
        public ColyseusRoom<State> Room { get; private set; }

        [SerializeField] private bool _connectFromInit = true;

        public void Init() {
            Instance.InitializeClient();

            if (_connectFromInit == true)
                ConnectAsync();
        }

        public async void ConnectAsync() {
            
            try {
                Room = await Instance.client.JoinOrCreate<State>(ROOM_KEY);
            }
            catch (Exception ex) {
                Debug.LogError($"Failed to join room: {ex.Message}");
            }
        }

        public async void DisconnectAsync() {
            await Room.Leave();
            Room = null;
        }

        protected override void OnDestroy() {
            base.OnDestroy();

            if (Room != null)
                DisconnectAsync();
        }
    }
}
