using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NodeGraphView
{
    [Serializable]
    public class LinkData
    {
        [SerializeField] public long linkPortID;
        [SerializeField] public long linkNodeID;

        public LinkData(long linkPortID, long linkNodeID)
        {
            this.linkPortID = linkPortID;
            this.linkNodeID = linkNodeID;
        }
    }

    [Serializable]
    public class PortSerializationData
    {
        [SerializeField]
        //端口ID
        public long portID;

        [SerializeField]
        //端口所属节点ID
        public long portNodeID;

        [SerializeField]
        //连接的端口ID
        public List<LinkData> linkData;

        public PortSerializationData(long portID, long portNodeID, List<LinkData> linkData)
        {
            this.portID = portID;
            this.portNodeID = portNodeID;
            this.linkData = linkData;
        }

        public void RemoveLinkDataByPortID(long portID)
        {
            if (linkData == null || linkData.Count <= 0)
            {
                return;
            }

            for (int i = linkData.Count - 1; i >= 0; i--)
            {
                var data = linkData[i];
                if (data.linkPortID == portID)
                {
                    linkData.RemoveAt(i);
                }
            }
        }

        public void Dispose()
        {
            if (linkData != null)
            {
                linkData.Clear();
                linkData = null;
            }
        }
    }
}


