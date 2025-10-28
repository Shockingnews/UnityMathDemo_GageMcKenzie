using System;
using Unity.Burst.Intrinsics;
using UnityEngine;


public class ChestsTables : MonoBehaviour
{
    public int woodChest;
    public int brozenChest;
    public int silverChest;
    public int goldChest;
    public int pltaniumChest;
    public int[] woodChestArry;
    public int[] brozenChestArry;
    public int[] silverChestArry;
    public int[] goldChestArry;
    public int[] pltaniumChestArry;
    



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int chestNums = UnityEngine.Random.Range(pltaniumChest, woodChest + 1);

        if (Input.GetKey(KeyCode.Space))
        {
            if (chestNums <= woodChest)
            {
                Debug.Log("hi");
            }
        }
    }
}
