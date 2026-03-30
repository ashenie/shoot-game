//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class LevelScripting : MonoBehaviour
//{
//    [SerializeField] private List<GameObject> hider1List;
//    [SerializeField] private List<GameObject> hider2List;
//    [SerializeField] private List<GameObject> hider3List;
//    [SerializeField] private List<GameObject> enemy1List;
//    [SerializeField] private List<GameObject> enemy2List;
//    [SerializeField] private Door door1;
//    [SerializeField] private Door door2;


//    private void Start()
//    {
//        LevelGrid.Instance.OnAnyUnitMovedGridPosition += LevelGrid_OnAnyUnitMovedGridPosition;
//        door1.onDoorOpened += (object sender, EventArgs e) =>
//        {
//            SetActiveGameObjectList(hider2List, false);
//        };
//        door2.onDoorOpened += (object sender, EventArgs e) =>
//        {
//            SetActiveGameObjectList(hider3List, false);
//        };
//    }

//    private void LevelGrid_OnAnyUnitMovedGridPosition(object sender, System.EventArgs e)
//    {
        
//    }

//    private void HideHiders(List<GameObject> hiderList)
//    {
//        foreach (GameObject hider in hiderList)
//        {

//        }
//    }

//    private void SetActiveGameObjectList(List<GameObject> hiderList, bool isActive)
//    {
//        foreach (GameObject hider in hiderList)
//        {

//        }
//    }
//}
