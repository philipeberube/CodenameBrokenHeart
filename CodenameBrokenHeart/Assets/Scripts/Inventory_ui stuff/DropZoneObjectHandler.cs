using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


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
        Collider2D[] cols = Physics2D.OverlapBoxAll(col.bounds.center, col.bounds.extents * 2, 0); //tofix
        foreach (Collider2D c in cols)
        {

            Debug.Log(c.name);

            if (c.gameObject.CompareTag("nodrop") && c != col)
            {

                Debug.Log("nodrop!");
                return false;

            }
            


        }

        foreach (Collider2D c in cols)
        {

            Debug.Log(c.name);

            if (c.gameObject.CompareTag("DropZone"))
            {

                Debug.Log("dropzone!");
                return true;

            }



        }
        return false;

        //gameObject.CompareTag("DropZone") && CheckTouchingCollider())

    }





}
