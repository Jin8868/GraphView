using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NodeGraphView
{
    [Serializable]
    public class GraphSoData : ScriptableObject
    {
        [SerializeField] public string graphName;

        [SerializeField] public List<NodeSoData> nodeSoDataList = new List<NodeSoData>();
        
        public void Dispose()
        {
            if (nodeSoDataList != null)
            {
                nodeSoDataList.Clear();
                nodeSoDataList = null;
            }
        }
    }
}

