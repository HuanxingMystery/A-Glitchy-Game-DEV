using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanTpChecker : MonoBehaviour
{
    public bool CanTp = true;



    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            CanTp = false;
        }
        else
        {
            CanTp = true;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
