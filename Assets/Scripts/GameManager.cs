using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject diamondList;
    [SerializeField] private GameObject enemies1List;
    [SerializeField] private GameObject enemies2List;
    [SerializeField] private GameObject lastDiamond;
    [SerializeField] private GameObject boss;
    [SerializeField] private Items items;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (diamondList.transform.childCount == 0) enemies1List.SetActive(true);
        if (enemies1List.transform.childCount == 0) enemies2List.SetActive(true);
        if (enemies2List.transform.childCount == 0) lastDiamond.SetActive(true);
        if (items.getSpawnBoss()) boss.SetActive(true);



    }
}
