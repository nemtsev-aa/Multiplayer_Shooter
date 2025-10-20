using System.Collections.Generic;
using UnityEngine;

namespace CharactersService {

    public abstract class Character : MonoBehaviour {
        public bool IsInit { get; protected set; }

        protected List<ICharacterFixedUpdateComponent> FixedUpdateComponents = new();
        protected List<ICharacterUpdateComponent> UpdateComponents = new();
        
        public virtual void Init() {
            InitComponents();

            IsInit = true;
        }

        protected abstract void InitComponents();

        protected abstract bool GetUpdateCondition();

        private void FixedUpdate() {

            if (GetUpdateCondition() == false)
                return;

            foreach (var iComponent in FixedUpdateComponents) {
                iComponent.Tick();
            }
        }

        private void Update() {

            if (GetUpdateCondition() == false)
                return;

            foreach (var iComponent in UpdateComponents) {
                iComponent.Tick(Time.deltaTime);
            }
        }
    }
}
