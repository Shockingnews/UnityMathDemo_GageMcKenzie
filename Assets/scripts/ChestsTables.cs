using System;
using Unity.Burst.Intrinsics;
using UnityEngine;
using TMPro;


public class ChestsTables : MonoBehaviour
{
    public TextMeshProUGUI ChestType;
    public TextMeshProUGUI ChestItem;
    public int woodChest;
    public int bronzeChest;
    public int silverChest;
    public int goldChest;
    public int platinumChest;
    public int[] woodChestArray = {500,250,100,50,25};
    public int[] bronzeChestArray  = {500,250,150,75,50};
    public int[] silverChestArray = {400,200,175,150,100};
    public int[] goldChestArray = {0,500,250,200,150};
    public int[] platinumChestArray = {1,0,250,225,200};
    



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int chestNums = UnityEngine.Random.Range(1, woodChest + 1);
        
        int bronzeNums = UnityEngine.Random.Range(1, bronzeChestArray[0] + 1);
        int silverNums = UnityEngine.Random.Range(1, silverChestArray[0] + 1);
        int goldNums = UnityEngine.Random.Range(1, goldChestArray[1] + 1);
        int platinumNums = UnityEngine.Random.Range(1, platinumChestArray[2] + 1);
        if (Input.GetKeyDown(KeyCode.Space)) 
        {
            if (chestNums <= platinumChest)
            {
                ChestType.GetComponent<TextMeshProUGUI>().text = "platinum Chest";
                if (platinumNums <= platinumChestArray[0])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Common Item";
                }
                else if (platinumNums <= platinumChestArray[4])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "legendary Item";
                }
                else if (platinumNums <= platinumChestArray[3])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Epic Item";
                }
                else if (platinumNums <= platinumChestArray[2])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Rare Item";
                }
                else if (platinumNums <= platinumChestArray[1])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Uncommon Item";
                }

                
            }
            else if (chestNums <= goldChest)
            {
                ChestType.GetComponent<TextMeshProUGUI>().text = "gold Chest";
                if (goldNums <= goldChestArray[4])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "legendary Item";
                }
                else if (goldNums <= goldChestArray[3])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Epic Item";
                }
                
                else if (goldNums <= goldChestArray[2])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Rare Item";
                }
                else if (goldNums <= goldChestArray[1])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Uncommon Item";
                }
                if (platinumNums <= platinumChestArray[0])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Common Item";
                }
                
            }
            else if (chestNums <= silverChest)
            {
                ChestType.GetComponent<TextMeshProUGUI>().text = "silver Chest";
                if (silverNums <= silverChestArray[4])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "legendary Item";
                }
                else if (silverNums <= silverChestArray[3])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Epic Item";
                }
                else if (silverNums <= silverChestArray[2])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Rare Item";
                }
                else if (silverNums <= silverChestArray[1])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Uncommon Item";
                }
                else if (silverNums <= silverChestArray[0])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Common Item";
                }
                
            }
            else if (chestNums <= bronzeChest)
            {
                ChestType.GetComponent<TextMeshProUGUI>().text = "bronze Chest";
                if (bronzeNums <= bronzeChestArray[4])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "legendary Item";
                }
                else if (bronzeNums <= bronzeChestArray[3])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Epic Item";
                }
                else if (bronzeNums <= bronzeChestArray[2])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Rare Item";
                }
                else if (bronzeNums <= bronzeChestArray[1])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Uncommon Item";
                }
                else if (bronzeNums <= bronzeChestArray[0])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Common Item";
                }
                
            }
            else if (chestNums <= woodChest)
            {
                int woodNums = UnityEngine.Random.Range(1, woodChestArray[0] + 1);
                ChestType.GetComponent<TextMeshProUGUI>().text = "wood Chest";
                if (woodNums <= woodChestArray[4])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "legendary Item";
                    
                }
                else if (woodNums <= woodChestArray[3])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Epic Item";
                   
                }
                else if (woodNums <= woodChestArray[2])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Rare Item";
                    
                }
                else if (woodNums <= woodChestArray[1])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Uncommon Item";
                    
                }
                else if (woodNums <= woodChestArray[0])
                {
                    ChestItem.GetComponent<TextMeshProUGUI>().text = "Common Item";
                    
                }
                
                
                
                
                
            }
        }
    }
}
