using System.Collections;
using System.Collections.Generic;
using NodeGraphView;
using UnityEngine;
using UnityEngine.UIElements;



public class StartNode : NodeBase
{
    public StartNodeData startNodeData;

    
    private Toggle checkBox;
    
    protected override void InitData()
    {
        
        if (nodeData.userData != null)
        {
            startNodeData = nodeData.userData as StartNodeData;
        }
        else
        {
            startNodeData = new StartNodeData();
            startNodeData.isStartNode = true;
        }

    }

    protected override void InitComponent()
    {
        base.InitComponent();
        
        var horizontalContainer = new VisualElement();
        horizontalContainer.style.flexDirection = FlexDirection.Row; // 设置为水平排列
        horizontalContainer.style.alignItems = Align.Center; // 垂直居中对齐

        checkBox = new Toggle();
        checkBox.SetEnabled(false);
        checkBox.value = startNodeData.isStartNode;
        
        var label = new Label("初始节点");
        
        horizontalContainer.Add(checkBox);
        horizontalContainer.Add(label);
        
        extensionContainer.Add(horizontalContainer);
    }

    public override NodeSerializationData GetSerializationData()
    {
        StartNodeData serializationData = new StartNodeData();
        serializationData.isStartNode = true;
        serializationData.nodeID =  nodeData.nodeID;
        serializationData.outputPortDataList = nodeData.outputPortDataList;
        serializationData.intputPortDataList = nodeData.intputPortDataList;
        return serializationData;
    }
}
