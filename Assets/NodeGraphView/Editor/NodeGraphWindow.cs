using System;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = System.Object;

namespace NodeGraphView.Editor
{
    public class NodeGraphWindow : EditorWindow
    {
        protected static NodeGraphView m_graphView;
        protected Toolbar m_toolBar;
        
        [MenuItem("★Tools★/NodeGraphWindow")]
        public static void ShowExample()
        {

            GetWindow<NodeGraphWindow>();
        }

        [MenuItem("★Tools★/CreateGraph")]
        public static void CreateGraph()
        {
            GraphEditorUnility.CreateDefaultGraph();
        }

        [OnOpenAsset(0)]
        public static bool OnOpen(int instanceID, int line)
        {
            Object nodeGraph = EditorUtility.InstanceIDToObject(instanceID);
            if (nodeGraph is GraphSoData graphSoData)
            {
                Open(graphSoData);
                return true;
            }
            return false;
        }

        protected static void Open(GraphSoData nodeGraph)
        {
            ShowExample();
            m_graphView.SetGraphData(nodeGraph);
            m_graphView.RebuildGraph();
        }

        public void OnEnable()
        {
            Init();
        }

        public virtual void Init()
        {
            rootVisualElement.style.flexDirection = FlexDirection.Column;
            AddToolBar();
            GraphSoData graphSoDataBase = ScriptableObject.CreateInstance<GraphSoData>();
            m_graphView = new NodeGraphView();
            m_graphView.Init(graphSoDataBase);

            // 让GraphView占据剩余空间
            m_graphView.style.flexGrow = 1;

            rootVisualElement.Add(m_graphView);
        }

        protected virtual void AddToolBar()
        {
            m_toolBar = new Toolbar();
            //// 设置工具栏样式（确保可见）
            //toolbar.style.height = 30;
            //// 关键修复：设置工具栏宽度为100%
            //toolbar.style.width = Length.Percent(100);

            //// 设置背景色使其可见
            //toolbar.style.backgroundColor = new Color(0.15f, 0.15f, 0.15f);
            Button saveBtn = new Button();
            saveBtn.text = "保存";
            saveBtn.clicked += SaveBtnClick;
            m_toolBar.Add(saveBtn);

            rootVisualElement.Add(m_toolBar);
        }

        private void SaveBtnClick()
        {
            if (m_graphView == null)
            {
                return;
            }

            m_graphView.SaveData();
        }

        public virtual void OnDestroy()
        {
            if (m_graphView != null)
            {
                rootVisualElement.Remove(m_graphView);
                m_graphView.Dispose();
                m_graphView = null;
            }
        }
    }

}

