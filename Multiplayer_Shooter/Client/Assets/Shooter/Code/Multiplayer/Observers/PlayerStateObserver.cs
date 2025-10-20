using System;
using System.Collections.Generic;

namespace Multiplayer {

    public abstract class PlayerStateObserver : IDisposable {
        protected readonly MultiplayerManager _manager;

        public PlayerStateObserver(MultiplayerManager manager) {
            _manager = manager;
        }

        protected void CreateMessage(string key, Dictionary<string, object> value) =>
            _manager.Room.Send(key, value);

        public virtual void Dispose() { }
    }
}
