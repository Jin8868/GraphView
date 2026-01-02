using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace NodeGraphView.Editor
{
    public class GraphEditorUnility
    {
        private const string DEFAULT_FILE_SAVE_NAME = "NewGraph{0}";

        private const string DEFAULT_FILE_NAME = "NewGraph{0}.asset";

        private const string DEFAULT_FILE_PATH = "Assets/NodeGraphView/Model/GraphData";

        private const string BYTES_FILE_PATH = "Assets/Resources";

        #region 创建默认图/默认节点
        public static NodeSoData CreateDefaultNodeData(bool isStartNode)
        {
            NodeSoData defaultSoData = ScriptableObject.CreateInstance<NodeSoData>();

            defaultSoData.name = "node";
            defaultSoData.nodeID = GraphUtility.GenerateID();
            defaultSoData.nodeTitle = "New Node";
            defaultSoData.nodePos = new Vector2(200, 200);
            
            defaultSoData.outputPortDataList = new List<PortSerializationData>();
            defaultSoData.intputPortDataList = new List<PortSerializationData>();
            //起始节点加入输出node
            if (isStartNode)
            {
                defaultSoData.nodeFullTypeName = typeof(StartNode).FullName;
                StartNodeData startNodeData = new StartNodeData();
                startNodeData.isStartNode = true;
                defaultSoData.userData = startNodeData;
                defaultSoData.AddOutputPortData();
            }
            else
            {
                defaultSoData.nodeFullTypeName = typeof(NodeBase).FullName;
            }
            
            return defaultSoData;
        }

        public static void CreateDefaultGraph()
        {

            GraphSoData graph = ScriptableObject.CreateInstance<GraphSoData>();


            int soFileCount = CountFilesExcludingMeta(DEFAULT_FILE_PATH);
            string defaultFileName = string.Format(DEFAULT_FILE_NAME, soFileCount);
            string defaultFilePath = System.IO.Path.Combine(DEFAULT_FILE_PATH, defaultFileName);

            graph.graphName = string.Format(DEFAULT_FILE_SAVE_NAME, soFileCount);


            AssetDatabase.CreateAsset(graph, defaultFilePath);


            NodeSoData defaultNode = CreateDefaultNodeData(true);


            graph.nodeSoDataList.Add(defaultNode);
            AssetDatabase.AddObjectToAsset(defaultNode, graph);
            
            EditorUtility.SetDirty(graph);
            EditorUtility.SetDirty(defaultNode);
            AssetDatabase.SaveAssets();
        }

        public static T CreateGraphSoData<T>() where T : GraphSoData
        {
            T graph = ScriptableObject.CreateInstance<T>();


            int soFileCount = CountFilesExcludingMeta(DEFAULT_FILE_PATH);
            string defaultFileName = string.Format(DEFAULT_FILE_NAME, soFileCount);
            string defaultFilePath = System.IO.Path.Combine(DEFAULT_FILE_PATH, defaultFileName);

            graph.graphName = string.Format(DEFAULT_FILE_SAVE_NAME, soFileCount);


            AssetDatabase.CreateAsset(graph, defaultFilePath);


            NodeSoData defaultNode = CreateDefaultNodeData(true);


            graph.nodeSoDataList.Add(defaultNode);
            AssetDatabase.AddObjectToAsset(defaultNode, graph);
            
            EditorUtility.SetDirty(graph);
            EditorUtility.SetDirty(defaultNode);
            AssetDatabase.SaveAssets();

            return graph;
        }
        #endregion

        #region 添加节点到图中
        public static void AddNodeToGraph(NodeSoData node, GraphSoData graph)
        {
            if (node == null || graph == null)
            {
                Debug.LogError("node or graph is null!");
            }


            graph.nodeSoDataList.Add(node);
            AssetDatabase.AddObjectToAsset(node, graph);


            EditorUtility.SetDirty(graph);
            EditorUtility.SetDirty(node);
            AssetDatabase.SaveAssets();
        }

        public static void RemoveNode(NodeSoData node, GraphSoData graph)
        {
            graph.nodeSoDataList.Remove(node);
            AssetDatabase.RemoveObjectFromAsset(node);
            EditorUtility.SetDirty(graph);
            AssetDatabase.SaveAssets();

            node.Dispose();
        }

        public static void RemoveNodeByID(long nodeID, GraphSoData graph)
        {
            for (int i = graph.nodeSoDataList.Count - 1; i >= 0; i--)
            {
                var nodeData = graph.nodeSoDataList[i];
                if (nodeData == null)
                {
                    continue;
                }

                if (nodeData.nodeID == nodeID)
                {
                    graph.nodeSoDataList.RemoveAt(i);
                    AssetDatabase.RemoveObjectFromAsset(nodeData);
                    EditorUtility.SetDirty(graph);
                    AssetDatabase.SaveAssets();
                    nodeData.Dispose();
                    break;
                }
            }
        }
        #endregion

        #region 保存图
        public static void SaveDataToBytes(string data, string fileName)
        {
            if (!Directory.Exists(BYTES_FILE_PATH))
            {
                Directory.CreateDirectory(BYTES_FILE_PATH);
            }

            fileName = fileName + ".json";
            string fileFullPath = Path.Combine(BYTES_FILE_PATH, fileName);
            if (!File.Exists(fileFullPath))
            {
               
                using (FileStream fs = File.Create(fileFullPath))
                {

                } 

            }

            File.WriteAllText(fileFullPath, data);
            EditorUtility.DisplayDialog("保存成功!", $"保存路径:{fileFullPath}","确定");
            AssetDatabase.Refresh();
        }

        public static int CountFilesExcludingMeta(string folderPath)
        {
            if (!AssetDatabase.IsValidFolder(folderPath))
            {
                return 0;
            }

            string[] allFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
            int count = 0;

            foreach (string file in allFiles)
            {
                if (!file.EndsWith(".meta"))
                {
                    count++;
                }
            }

            return count;
        }
        #endregion

    }
}

