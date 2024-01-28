using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeapongIgnoreCollision : MonoBehaviour
{

    public void IgnoreCol(Collider2D[] col)
    {

        for (int i = 0; i < col.Length; i++)
        {
            for (int k = i + 1; k < col.Length; k++)
            {
                Physics2D.IgnoreCollision(col[i], col[k]);
            }
        }
    }
}
