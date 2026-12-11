using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Inventory : MonoBehaviour
{

    [SerializeField] public int healthBonus;
    [SerializeField] public int damageBonus;
    [SerializeField] public float speedBonus;
    
    [SerializeField] public List<GameObject> ownedItems;
    [SerializeField] public List<GameObject> equippedBuffs;
    [SerializeField] Scene scene;
    [SerializeField] int lagtime;

    [SerializeField] Camera camera;

    //Scene InventoryScene = SceneManager.GetSceneByName("inventory_UI");
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scene = SceneManager.GetSceneByName("inventory_UI");
        if(scene != null)
        {
            Debug.Log("scene assigned successfully");
        }
        else
        {
            Debug.Log("scene not assigned");
        }

        StartCoroutine(getCam2());

        

    }

    public void CollectItem(GameObject buffItem, Vector3 SpawnPos)
    {
        ownedItems.Add(buffItem);
        Debug.Log("buff itm added to 'owned items' ");
        
        InstantiateInInventory(buffItem, SpawnPos);
        Debug.Log("itm instantiated");
    }

    public void EquipItem(GameObject buffItem)
    {
        buffItem.GetComponent<BuffItem>().isApplied = true;
        Debug.Log("item equipped");

        equippedBuffs.Add(buffItem);

    }

    public void UnequipItem(GameObject buffItem)
    {
        equippedBuffs.Remove(buffItem);

        buffItem.GetComponent<BuffItem>().isApplied = false;
    }

    private void InstantiateInInventory(GameObject itm, Vector3 spawnPos)
    {
        //GameObject newBuff = Instantiate(itm, spawnPos, Quaternion.identity);
        camera.enabled = true;
        Time.timeScale = 0f;

        GameObject newItm = Instantiate(itm, spawnPos, Quaternion.identity);
        SceneManager.MoveGameObjectToScene(newItm, SceneManager.GetSceneByName("inventory_UI"));
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    private IEnumerator getCam2()
    {
        yield return new WaitForSeconds(lagtime+0.5f);


        camera = GetComponent<SceneInputHandler>().camera;

    }
}
