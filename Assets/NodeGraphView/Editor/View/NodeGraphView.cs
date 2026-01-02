using NodeGraphView.Editor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace NodeGraphView
{
    public class NodeGraphView : GraphView
    {
        private Vector2 m_mouseDownPos;

        private List<Port> m_tempCanLinkPort;

        private Dictionary<Type, string> nodeTypeMap = new Dictionary<Type, string>();

        protected GraphSoData m_graphData;

        #region 初始化

        public virtual void Init(GraphSoData graphData)
        {
            m_graphData = graphData;
            IntData();
            Draw();
        }

        protected virtual void IntData()
        {
            m_tempCanLinkPort = new List<Port>();
            CollectNodeTypes();
        }

        public void SetGraphData(GraphSoData graphData)
        {
            m_graphData = graphData;
        }

        protected virtual void Draw()
        {
            AddStyle();
            AddBackGroud();
            AddManipulator();

            //this.StretchToParentSize();
        }

        public void RebuildGraph()
        {
            ClearNodeAndEdge();
            CreateNode(m_graphData.nodeSoDataList);
        }
        #endregion

        #region 添加样式
        protected virtual void AddStyle()
        {
            string path = "Assets/NodeGraphView/Editor/NodeGraphWindow.uss";
            StyleSheet styleSheet = UnityEditor.AssetDatabase.LoadAssetAtPath<StyleSheet>(path);

            styleSheets.Add(styleSheet);
        }

        private void AddBackGroud()
        {
            GridBackground gridBackground = new GridBackground();

            gridBackground.StretchToParentSize();

            Insert(0, gridBackground);
        }

        private void AddManipulator()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new ContentZoomer());

            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(new ContextualMenuManipulator(evt => BuildNodeCreationMenu(evt)));
            graphViewChanged += OnGraphViewChanged;
            RegisterCallback<MouseDownEvent>(OnGraphMouseDown);
            RegisterCallback<MouseUpEvent>(OnGraphMouseUp);
        }

        private void OnGraphMouseUp(MouseUpEvent evt)
        {
            foreach (var item in selection)
            {
                if (item is NodeBase node)
                {
                    node.nodeData.nodePos = node.GetPosition().position;
                    SaveGraph();
                }

            }
        }

        private void OnGraphMouseDown(MouseDownEvent evt)
        {
            m_mouseDownPos = evt.mousePosition;
        }
        
        private void CollectNodeTypes()
        {
            nodeTypeMap.Clear();


            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var assembly in assemblies)
            {
                try
                {
                    var types = assembly.GetTypes()
                        .Where(t =>
                             (t == typeof(NodeBase) || t.IsSubclassOf(typeof(NodeBase))) &&
                             !t.IsAbstract &&
                             !t.IsGenericType)
                         .ToList();

                    foreach (var type in types)
                    {

                        nodeTypeMap[type] = type.FullName;
                    }
                }
                catch (ReflectionTypeLoadException)
                {
                   
                }
            }
            
            nodeTypeMap = nodeTypeMap
                .OrderBy(kvp => kvp.Value)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }


        private void BuildNodeCreationMenu(ContextualMenuPopulateEvent evt)
        {

            evt.menu.AppendSeparator();

            var subMenu = evt.menu;

            foreach (var type in nodeTypeMap)
            {
                string itemName = $"Create Node/{type.Value}";
                subMenu.AppendAction(
                   itemName,
                   action => CreateNode(type.Key, action.eventInfo.mousePosition),
                   action => DropdownMenuAction.Status.Normal
               );
            }
        }

        /// <summary>
        /// ????????????Port
        /// </summary>
        /// <param name="startPort"></param>
        /// <param name="nodeAdapter"></param>
        /// <returns></returns>
        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            m_tempCanLinkPort.Clear();
            PortSerializationData startPortData = startPort.userData as PortSerializationData;
            if (startPortData == null)
            {
                Debug.LogError("?????????????????!");
                return null;
            }

            foreach (var port in ports)
            {
                PortSerializationData portData = port.userData as PortSerializationData;


                if (startPort.direction == port.direction)
                {
                    continue;
                }
                
                if (portData.portID == startPortData.portID)
                {

                    continue;
                }
                
                if (portData.portNodeID == startPortData.portNodeID)
                {
                    continue;
                }

                m_tempCanLinkPort.Add(port);
            }

            return m_tempCanLinkPort;
        }

        protected virtual GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
        {
            if (graphViewChange.edgesToCreate != null && graphViewChange.edgesToCreate.Count > 0)
            {
              
                foreach (Edge edge in graphViewChange.edgesToCreate)
                {
                    Port outputPort = edge.output;
                    Port inputPort = edge.input;
                    
                    OnEdgeConnected(outputPort, inputPort);
                }


            }

            if (graphViewChange.elementsToRemove != null)
            {
                foreach (var element in graphViewChange.elementsToRemove)
                {
                    if (element is Edge edge)
                    {
                        OnEdgeDeleted(edge);
                    }
                    else
                    {
                        var nodesToDelete = graphViewChange.elementsToRemove.OfType<NodeBase>().ToList();
                        foreach (var node in nodesToDelete)
                        {
                            
                            var edgesConnected = edges.ToList().Where(edge => edge.input.node == node || edge.output.node == node).ToList();

                            foreach (var nodeEdge in edgesConnected)
                            {
                              
                                OnEdgeDeleted(nodeEdge);
                            }
                        }
         
                        foreach (var node in nodesToDelete)
                        {
                            OnNodeDeleted(node);
                        }
                    }
                    SaveGraph();
                }
            }

            return graphViewChange;
        }

        protected virtual void OnNodeDeleted(NodeBase node)
        {
            if (node == null || node.nodeData == null)
            {
                return;
            }
            GraphEditorUnility.RemoveNodeByID(node.nodeData.nodeID, m_graphData);

            RemoveElement(node);
            
        }

        protected virtual void OnEdgeDeleted(Edge edge)
        {
            var inputPortData = edge.input.userData as PortSerializationData;
            var outputPortData = edge.output.userData as PortSerializationData;
            //Debug.Log($"inputPortData-Remove: {inputPortData.portID};OutputPortData-Remove: {outputPortData.portID}");
            inputPortData.RemoveLinkDataByPortID(outputPortData.portID);
            outputPortData.RemoveLinkDataByPortID(inputPortData.portID);
            RemoveElement(edge);
        }
        
        public void DisconnectPort(Port port)
        {
            // 确保在GraphView中操作
            // 复制当前连接列表（因为删除过程中会修改原始集合）
            var edges = port.connections.ToList();
            foreach (var edge in edges)
            {
                OnEdgeDeleted(edge);
                
                // 断开输入输出端口的连接
                if (edge.input != null)
                    edge.input.Disconnect(edge);
                if (edge.output != null)
                    edge.output.Disconnect(edge);
                
                // 从GraphView中移除连线
                RemoveElement(edge);
            }
        }

        protected virtual void LinkNode()
        {
            foreach (var node in nodes)
            {
                NodeBase nodeBase = node as NodeBase;

                if (nodeBase == null)
                {
                    continue;
                }
                foreach (var portData in nodeBase.nodeData.outputPortDataList)
                {
                    long curPortID = portData.portID;
                    Port curPort = GetPortByID(curPortID);
                    foreach (var linkData in portData.linkData)
                    {
                        long linkPortID = linkData.linkPortID;
                        Port linkPort = GetPortByID(linkPortID);
                        if (linkPort == null)
                        {
                            Debug.LogError($"nodeID={nodeBase.nodeData.nodeID} linkPortID={linkPortID},port is null");
                        }
                        var edge = curPort.ConnectTo(linkPort);
                        AddElement(edge);
                    }
                }
            }
        }

        protected virtual void OnEdgeConnected(Port outputPort, Port inputPort)
        {
            PortSerializationData outputData = outputPort.userData as PortSerializationData;
            PortSerializationData inputData = inputPort.userData as PortSerializationData;

            outputData.linkData.Add(new LinkData(inputData.portID, inputData.portNodeID));
            inputData.linkData.Add(new LinkData(outputData.portID, outputData.portNodeID));
        }
        #endregion

        #region 创建/清空Node
        // 创建节点
        private void CreateNode(Type nodeType, Vector2 screenPosition)
        {
            Vector2 graphPosition = viewTransform.matrix.inverse.MultiplyPoint(screenPosition);
            
            NodeBase node = (NodeBase)Activator.CreateInstance(nodeType);
            node.Init(this,m_graphData.nodeSoDataList.Count <= 0);
            node.nodeData.nodeFullTypeName = nodeType.FullName;
            GraphEditorUnility.AddNodeToGraph(node.nodeData, m_graphData);

            node.SetPosition(new Rect(graphPosition, Vector2.zero));
            node.nodeData.nodePos = graphPosition;
   
            AddElement(node);

        }

        public virtual void ClearNodeAndEdge()
        {
            if (contentContainer == null || contentContainer.childCount <= 0)
            {
                return;
            }

            for (int i = contentContainer.childCount - 1; i >= 0; i--)
            {
                var elementItem = contentContainer.ElementAt(i);

                //???Node
                if (elementItem is NodeBase node)
                {
                    contentContainer.RemoveAt(i);
                }

                //???Edge
                if (elementItem is Edge edge)
                {
                    contentContainer.RemoveAt(i);
                }
            }
        }

        public virtual List<NodeBase> CreateNode(List<NodeSoData> nodeDataList)
        {

            if (nodeDataList == null || nodeDataList.Count <= 0)
            {
                return null;
            }

            List<NodeBase> nodeViewList = new List<NodeBase>(nodeDataList.Count);

            foreach (NodeSoData node in nodeDataList)
            {
                Type nodeType = Type.GetType(node.nodeFullTypeName);
                NodeBase newNode = (NodeBase)Activator.CreateInstance(nodeType);
                newNode.Init(node, this);
                nodeViewList.Add(newNode);
                AddElement(newNode);
            }
            
            LinkNode();

            return nodeViewList;
        }
        #endregion

        #region 获取Node和Port
        protected virtual NodeBase GetNodeByID(long nodeID)
        {
            if (nodeID <= 0)
            {
                return null;
            }

            foreach (var node in nodes)
            {
                NodeBase nodeBase = node as NodeBase;
                if (nodeBase == null)
                {
                    continue;
                }

                if (nodeBase.nodeData.nodeID == nodeID)
                {
                    return nodeBase;
                }
            }

            Debug.Log($"ID={nodeID}?????????????!");
            return null;
        }

        protected virtual Port GetPortByID(long portID)
        {
            if (portID <= 0)
            {
                return null;
            }

            foreach (var port in ports)
            {
                var portData = port.userData as PortSerializationData;
                if (portData == null)
                {
                    continue;
                }

                if (portData.portID == portID)
                {
                    return port;
                }
            }
            Debug.Log($"portID={portID}?????????????!");
            return null;
        }
        #endregion

        #region 保存图

        /// <summary>
        /// 保存Graph
        /// </summary>
        public void SaveGraph()
        {
            if (m_graphData == null)
            {
                Debug.Log("当前的Graph为空!");
                return;
            }
            EditorUtility.SetDirty(m_graphData);
            AssetDatabase.SaveAssets();
        }

        public virtual void SaveData()
        {
            List<NodeSerializationData> nodeSaveData = new List<NodeSerializationData>();
            foreach (var node in nodes)
            {
                if (node == null)
                {
                    continue;
                }

                if (node is NodeBase nodeBase)
                {
                    nodeSaveData.Add(nodeBase.GetSerializationData());
                }
            }

            if (nodeSaveData.Count <= 0)
            {
                Debug.Log("Graph的Node数量为0!");
                return;
            }

            // string data = MergeUnsafe(nodeSaveData);
            var data = MergeNodeData(nodeSaveData);
            GraphEditorUnility.SaveDataToBytes(data, m_graphData.graphName);
        }

        private static string MergeUnsafe(List<NodeSerializationData> nodeData)
        {
            StringBuilder sb = new StringBuilder("[");
            for (int i = 0; i < nodeData.Count; i++)
            {
                string data = nodeData[i].Serialize();
                //Debug.Log(data);
                sb.Append(data);
                if (i < nodeData.Count - 1)
                {
                    sb.Append(",");
                }
            }
            sb.Append("]");
            return sb.ToString();
        }

        private string MergeNodeData(List<NodeSerializationData> nodeData)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < nodeData.Count; i++)
            {
                string data = nodeData[i].Serialize();
                //Debug.Log(data);
                sb.Append(data);
                if (i < nodeData.Count - 1)
                {
                    sb.Append("|");
                }
            }

            return sb.ToString();
        }
        #endregion

        public virtual void Dispose()
        {
            ClearNodeAndEdge();

            graphViewChanged = null;

            if (m_tempCanLinkPort != null)
            {
                m_tempCanLinkPort.Clear();
                m_tempCanLinkPort = null;
            }
        }
    }
}

