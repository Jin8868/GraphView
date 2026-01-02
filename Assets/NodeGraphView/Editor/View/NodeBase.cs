using NodeGraphView.Editor;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;


namespace NodeGraphView
{
    public class NodeBase : Node
    {
        public NodeGraphView nodeGraphView { get; private set; }

        public NodeSoData nodeData;

        private bool isResizing;
        private Vector2 resizeStartPosition;
        private Vector2 resizeStartSize;

        protected VisualElement resizeHandle;
        protected Vector2 minSize = new Vector2(185, 80);
        protected Vector2 maxSize = new Vector2(800, 600);

        private StyleColor m_originColor;

        #region 初始化

        public virtual void Init(NodeSoData nodeData, NodeGraphView nodeGraphView)
        {
            this.nodeGraphView = nodeGraphView;
            this.nodeData = nodeData;
            InitData();
            InitComponent();
            Refresh();
        }

        public virtual void Init(NodeGraphView nodeGraphView, bool isStartNode)
        {
            this.nodeGraphView = nodeGraphView;
            nodeData = GraphEditorUnility.CreateDefaultNodeData(isStartNode);
            InitData();
            InitComponent();
            Refresh();
        }

        protected virtual void InitData()
        {
            m_originColor = titleContainer.style.backgroundColor;
        }

        public virtual void Refresh()
        {
            RefreshExpandedState();
        }

        protected virtual void InitComponent()
        {
            AddStyle();
            SetPosition(new Rect(nodeData.nodePos, Vector2.zero));

            InitTitleLabel();
            
            InitPort();
            
            AddResizeHandle();
        }

        private void InitTitleLabel()
        {
            TextField textField = new TextField()
            {
                value = nodeData.nodeTitle
            };

            titleContainer.Insert(0, textField);
        }

        public virtual void InitPort()
        {
            //初始化输入端口
            if (nodeData.intputPortDataList != null && nodeData.intputPortDataList.Count > 0)
            {
                foreach (var port in nodeData.intputPortDataList)
                {
                    InstantiatePort(port,nodeData.intputPortDataList,Direction.Input,inputContainer);
                }
            }

            //初始化输出端口
            if (nodeData.outputPortDataList != null && nodeData.outputPortDataList.Count > 0)
            {
                foreach (var port in nodeData.outputPortDataList)
                {
                    InstantiatePort(port,nodeData.outputPortDataList,Direction.Output,outputContainer);
                }
            }
        }


        #endregion

        #region 添加样式

        protected virtual void AddStyle()
        {
            string path = "Assets/NodeGraphView/Editor/NodeGraphWindow.uss";
            StyleSheet styleSheet = UnityEditor.AssetDatabase.LoadAssetAtPath<StyleSheet>(path);

            styleSheets.Add(styleSheet);

            extensionContainer.AddToClassList("extension-container");
        }



        #endregion

        #region 创建/添加端口port
        protected Button AddButtonToContainer(string text, Action clickCallBack, VisualElement container, int index)
        {
            if (container == null)
            {
                return null;
            }

            Button newBtn = new Button();
            newBtn.text = text;
            newBtn.clicked += clickCallBack;
            container.Insert(index, newBtn);

            return newBtn;
        }

        protected virtual void AddOutputButton()
        {
           // AddButtonToContainer("添加输出端口", AddOutPutPort, outputContainer, 0);
        }

        protected virtual void AddInputButton()
        {
            // if (nodeData.isStartNode)
            // {
            //     return;
            // }
            //
            // AddButtonToContainer("添加输入端口", AddInputPort, inputContainer, 0);
        }

        protected virtual Port AddPortToContainer(long nodeID, List<PortSerializationData> portList,
            Orientation orientation, Direction direction, Port.Capacity capacity, Type type, VisualElement container)
        {
            PortSerializationData portData =
                new PortSerializationData(GraphUtility.GenerateID(), nodeID, new List<LinkData>());

            // Port newPort = InstantiatePort(orientation, direction, capacity, type);
            // portList.Add(portData);
            // newPort.userData = portData;
           
            //container.Add(newPort);

            Port newPort = InstantiatePort(portData,portList,direction,container);
            portList.Add(portData);
            
            RefreshExpandedState();
            
            return newPort;
        }

        public virtual void AddOutPutPort()
        {
            AddPortToContainer(nodeData.nodeID, nodeData.outputPortDataList, Orientation.Horizontal, Direction.Output,
                Port.Capacity.Multi, typeof(bool), outputContainer);
        }

        public virtual void AddInputPort()
        {
            AddPortToContainer(nodeData.nodeID, nodeData.intputPortDataList, Orientation.Horizontal, Direction.Input,
                Port.Capacity.Multi, typeof(bool), inputContainer);
        }
        
        private Port InstantiatePort(PortSerializationData portData, List<PortSerializationData> portDataList,Direction direction, VisualElement portContainer)
        {
            // 创建一个水平布局的容器来放置删除按钮和端口
            var horizontalContainer = new VisualElement();
            horizontalContainer.style.flexDirection = FlexDirection.RowReverse; // 设置为水平排列
            horizontalContainer.style.alignItems = Align.Center; // 垂直居中对齐
            
            Port newPort = InstantiatePort(Orientation.Horizontal, direction, Port.Capacity.Multi, typeof(bool));
            newPort.name = string.Empty;
            newPort.userData = portData;
            
            // Button deleteButton = new Button();
            // deleteButton.text = "X";
            // deleteButton.clicked += Click;
            //
            // horizontalContainer.Add(deleteButton);
            horizontalContainer.Add(newPort);
            
            portContainer.Add(horizontalContainer);

            // void Click()
            // {
            //     portDataList.Remove(portData);
            //     nodeGraphView.DisconnectPort(newPort);
            //     deleteButton.clicked -= Click;
            //     
            //     portContainer.Remove(horizontalContainer);
            // }

            return newPort;
        }
       
        #endregion

        #region Get/Remove端口数据


        
         protected Port GetPortByID(long portID)
        {
            for (int i = 0; i < inputContainer.childCount; i++)
            {
                VisualElement element = inputContainer.ElementAt(i);
                if (element is Port port)
                {
                    var portData = port.userData as PortSerializationData;
                    if (portData.portID == portID)
                    {
                        return port;
                    }
                }
            }

            for (int i = 0; i < outputContainer.childCount; i++)
            {
                VisualElement element = outputContainer.ElementAt(i);
                if (element is Port port)
                {
                    var portData = port.userData as PortSerializationData;
                    if (portData.portID == portID)
                    {
                        return port;
                    }
                }
            }

            return null;
        }

        public void RemovePortByID(long portID)
        {
            for (int i = nodeData.intputPortDataList.Count - 1; i >= 0; i--)
            {
                var inputPort = nodeData.intputPortDataList[i];
                if (inputPort == null)
                {
                    continue;
                }

                if (inputPort.portID == portID)
                {
                    nodeData.intputPortDataList.RemoveAt(i);
                    Port port = GetPortByID(inputPort.portID);
                    inputContainer.Remove(port);
                    return;
                }
            }

            for (int i = nodeData.outputPortDataList.Count - 1; i >= 0; i--)
            {
                var outputPort = nodeData.outputPortDataList[i];
                if (outputPort == null)
                {
                    continue;
                }

                if (outputPort.portID == portID)
                {
                    nodeData.outputPortDataList.RemoveAt(i);
                    Port port = GetPortByID(outputPort.portID);
                    outputContainer.Remove(port);
                    return;
                }
            }
        }


        #endregion

        #region 序列化信息

        public virtual NodeSerializationData GetSerializationData()
        {
            return new NodeSerializationData(nodeData);
        }

        #endregion

        #region 添加拉伸、放大

        protected virtual void AddResizeHandle()
        {
            resizeHandle = new VisualElement();
            resizeHandle.style.position = Position.Absolute;
            resizeHandle.style.right = 0;
            resizeHandle.style.top = 0;
            resizeHandle.style.bottom = 0;
            resizeHandle.style.width = 10;
            resizeHandle.style.backgroundColor = Color.clear;
            resizeHandle.AddToClassList("resize-handle");

            Add(resizeHandle);

            resizeHandle.RegisterCallback<MouseDownEvent>(OnResizeHandleMouseDown);
            resizeHandle.RegisterCallback<MouseMoveEvent>(OnResizeHandleMouseMove);
            resizeHandle.RegisterCallback<MouseUpEvent>(OnResizeHandleMouseUp);
        }

        private void OnResizeHandleMouseDown(MouseDownEvent evt)
        {
            if (evt.button == 0) // 
            {
                isResizing = true;
                resizeStartPosition = evt.mousePosition;
                resizeStartSize = new Vector2(resolvedStyle.width, resolvedStyle.height);

                style.borderTopWidth = 2;
                style.borderBottomWidth = 2;
                style.borderLeftWidth = 2;
                style.borderRightWidth = 2;
                style.borderTopColor = Color.green;
                style.borderBottomColor = Color.green;
                style.borderLeftColor = Color.green;
                style.borderRightColor = Color.green;


                resizeHandle.CaptureMouse();
                evt.StopPropagation();
            }
        }

        private void OnResizeHandleMouseMove(MouseMoveEvent evt)
        {
            if (isResizing && resizeHandle.HasMouseCapture())
            {
                Vector2 delta = evt.mousePosition - resizeStartPosition;
                Vector2 newSize = resizeStartSize + new Vector2(delta.x, delta.y);


                newSize.x = Mathf.Clamp(newSize.x, minSize.x, maxSize.x);
                newSize.y = Mathf.Clamp(newSize.y, minSize.y, maxSize.y);


                style.width = newSize.x;

                RefreshPorts();
                evt.StopPropagation();
            }
        }

        private void OnResizeHandleMouseUp(MouseUpEvent evt)
        {
            if (isResizing && evt.button == 0)
            {
                isResizing = false;
                resizeHandle.ReleaseMouse();
                evt.StopPropagation();

                style.borderTopWidth = StyleKeyword.Null;
                style.borderBottomWidth = StyleKeyword.Null;
                style.borderLeftWidth = StyleKeyword.Null;
                style.borderRightWidth = StyleKeyword.Null;
                style.borderTopColor = StyleKeyword.Null;
                style.borderBottomColor = StyleKeyword.Null;
                style.borderLeftColor = StyleKeyword.Null;
                style.borderRightColor = StyleKeyword.Null;

                OnSizeChanged();
            }
        }

        protected virtual void OnSizeChanged()
        {
            //Debug.Log($"Node size changed to: {style.width.value} x {style.height.value}");
        }

        public override void SetPosition(Rect newPos)
        {
            base.SetPosition(newPos);
            UpdateResizeHandlePosition();
        }

        protected void UpdateResizeHandlePosition()
        {
            if (resizeHandle != null)
            {
                resizeHandle.style.right = 0;
                resizeHandle.style.bottom = 0;
            }
        }

        #endregion

        #region 设置颜色

        protected void ChangeColor(StyleColor color)
        {
            titleContainer.style.backgroundColor = color;
        }

        protected void ResetColor()
        {
            titleContainer.style.backgroundColor = m_originColor;
        }

        #endregion
    }
}