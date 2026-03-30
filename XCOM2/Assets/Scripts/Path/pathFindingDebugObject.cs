using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System;

public class pathFindingDebugObject : GridDebugObject
{
    [SerializeField] private TextMeshPro textMeshPro;
    [SerializeField] private TextMeshPro gCostText;
    [SerializeField] private TextMeshPro hCostText;
    [SerializeField] private TextMeshPro fCostText;

    private PathNode pathNode;

    public override void SetGridObject(object gridObject)
    {
        base.SetGridObject(gridObject);
        pathNode = (PathNode)gridObject;
    }

    protected override void Update()
    {
        base.Update();
        textMeshPro.text=pathNode.ToString();
        gCostText.text = pathNode.GetGCost().ToString();
        hCostText.text= pathNode.GetHCost().ToString();
        fCostText.text=pathNode.GetFCost().ToString();
    }
}
