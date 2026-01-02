using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NodeGraphView
{
    [Serializable]
    public class NodeSoData : ScriptableObject
    {
        [SerializeField] public string nodeFullTypeName;
        
        [SerializeField] public long nodeID;

        [SerializeField] public Vector2 nodePos;

        [SerializeField] public string nodeTitle;

        [SerializeField] public List<PortSerializationData> intputPortDataList;

        [SerializeField] public List<PortSerializationData> outputPortDataList;

        [SerializeReference] public System.Object userData;

        public NodeSoData(long nodeID, Vector2 nodePos, string nodeTitle)
        {
            this.nodeID = nodeID;
            this.nodePos = nodePos;
            this.nodeTitle = nodeTitle;

            intputPortDataList = new List<PortSerializationData>();
            outputPortDataList = new List<PortSerializationData>();
        }

        public NodeSoData(long nodeID, Vector2 nodePos, string nodeTitle,
            List<PortSerializationData> intputPortDataList, List<PortSerializationData> outputPortDataList)
        {
            this.nodeID = nodeID;
            this.nodePos = nodePos;
            this.nodeTitle = nodeTitle;
            this.intputPortDataList = intputPortDataList;
            this.outputPortDataList = outputPortDataList;
        }

        public virtual NodeSerializationData GetSerializationData()
        {
            NodeSerializationData nodeSerializationDataBase = new NodeSerializationData(this);
            return nodeSerializationDataBase;
        }

        public void AddInputPortData()
        {
            PortSerializationData portData =
                new PortSerializationData(GraphUtility.GenerateID() - 20, nodeID, new List<LinkData>());
            if (intputPortDataList == null)
            {
                intputPortDataList = new List<PortSerializationData>();
            }

            intputPortDataList.Add(portData);
        }

        public void AddOutputPortData()
        {
            PortSerializationData portData =
                new PortSerializationData(GraphUtility.GenerateID() - 30, nodeID, new List<LinkData>());
            if (outputPortDataList == null)
            {
                outputPortDataList = new List<PortSerializationData>();
            }

            outputPortDataList.Add(portData);
        }

        public void Dispose()
        {
            if (intputPortDataList != null)
            {
                intputPortDataList.Clear();
                intputPortDataList = null;
            }

            if (outputPortDataList != null)
            {
                outputPortDataList.Clear();
                outputPortDataList = null;
            }
        }
    }
}