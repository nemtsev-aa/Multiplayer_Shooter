using System;

namespace CharactersService {
    public interface IPlayerMover : IMover {
        event Action StateChanged;
    }
}

