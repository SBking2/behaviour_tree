using BT;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BTRunner : MonoBehaviour
{
    [SerializeField] private BehaviourTree m_tree;
    public BehaviourTree Tree { get; private set; }
    private State m_state;
    private void Start()
    {
        Tree = m_tree.Clone();
    }

    private void Update()
    {
        if (m_state != State.Success || m_state != State.Failure)
            m_state = Tree.Update();
    }
}
