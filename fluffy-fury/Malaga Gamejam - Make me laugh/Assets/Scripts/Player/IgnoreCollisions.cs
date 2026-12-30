using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnoreCollisions : MonoBehaviour
{
    private void Start()
    {
        var col = GetComponentsInChildren<Collider2D>();

        for (int i = 0; i < col.Length; i++)
        {
            for (int k = i+1; k < col.Length; k++)
            {
                Physics2D.IgnoreCollision(col[i], col[k]);
            }
        }
    }
}
