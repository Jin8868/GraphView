using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace NodeGraphView
{
    public class NodeSerializationData
    {
        public string typeFullName;

        public long nodeID;

        public string nodeTitle;
        
        public List<PortSerializationData> intputPortDataList;

        public List<PortSerializationData> outputPortDataList;
        

        public NodeSerializationData()
        {
            typeFullName = GetType().FullName;
        }

        public NodeSerializationData(NodeSoData nodeSoData)
        {
            typeFullName = GetType().FullName;
            nodeID = nodeSoData.nodeID;
            nodeTitle = nodeSoData.nodeTitle;
            intputPortDataList = nodeSoData.intputPortDataList;
            outputPortDataList = nodeSoData.outputPortDataList;
        }

        public NodeSerializationData(long nodeID, string nodeTitle, List<PortSerializationData> intputPortDataList, List<PortSerializationData> outputPortDataList)
        {
            typeFullName = GetType().FullName;
            this.nodeID = nodeID;
            this.nodeTitle = nodeTitle;
            this.intputPortDataList = intputPortDataList;
            this.outputPortDataList = outputPortDataList;
        }

        public virtual string Serialize()
        {
            return Newtonsoft.Json.JsonConvert.SerializeObject(this);
        }
    }
}

