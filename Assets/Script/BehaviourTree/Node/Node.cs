using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BT
{
    public enum State
    {
        Running,
        Success,
        Failure
    }

    public abstract class Node : ScriptableObject
    {
        public State state = State.Running;
        [HideInInspector] public bool is_started = false;
        [HideInInspector] public string guid;
        [HideInInspector] public Vector2 position;
        [HideInInspector] public BlackBoard black_board;
        [TextArea] public string description;
        public State Update()
        {
            if(!is_started)
            {
                OnStart();
                is_started = true;
            }

            state = OnUpdate();

            if(state == State.Success || state == State.Failure)
            {
                OnStop();
                is_started = false;
            }

            return state;
        }

        public virtual Node Clone()
        {
            return Instantiate(this);
        }
        protected abstract void OnStart();
        protected abstract void OnStop();
        protected abstract State OnUpdate();
    }
}
