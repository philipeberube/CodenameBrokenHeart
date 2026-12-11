using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using Unity.Collections;
using System.Reflection.Metadata.Ecma335;
using System.Collections.Generic;


public class DropZoneObjectHandler : MonoBehaviour
{
    //applied to draggable object- will read if oppsosing colider is a valid zone
    [SerializeField] public Collider2D col;
    [SerializeField] public List<Collider2D> cols;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        col = GetComponent<Collider2D>();
        
        
    }



    
/*foreach (Collider2D c in col.GetContactColliders(ContactFilter2D.noFilter, Unity.Collections.Allocator.Persistent))
{
    if(!c.gameObject.CompareTag("DropZone"))
    {
        return false;
                
    }
}*/


    private Collider2D GetSingleCol()
    {
        //revist

        cols = col.GetContactColliders(ContactFilter2D.noFilter, Allocator.Temp).ToList();

        if (cols.Count == 1 )
        {
            return cols[0];
        }
        else
        {
            return null;
        }
    }
    public bool CheckValidDrop()
    {
        Debug.Log("Verifying valid drop");
        Collider2D objCol = GetSingleCol();

        if (objCol != null)
        {
            if (objCol.gameObject.CompareTag("DropZone"))
            {
                Debug.Log("dropzone is valid");
                return true;
            }
            else
            {
                Debug.Log("Not touching dropZone");
                return false;
            }
        }
        else if (objCol  == null)
        {
            Debug.Log("touching multiple colliders");
            return false;
        }

        return false;
            //gameObject.CompareTag("DropZone") && CheckTouchingCollider())

    }


 


}
