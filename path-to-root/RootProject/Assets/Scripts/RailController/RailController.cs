using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RailController : MonoBehaviour
{
    public RailController rail;
    public RailController[] nextRail;
    public List<Transform> railsPoints;
    public Transform pTransform;
    public GameObject[] pObject;
    public int count = 0;
    public int principalRoot = 0;
    public float speed = 5;
    public bool canDecide = false;
    public GameObject buttoms;

    // Rail that is moving the player right now.
    private static RailController current;
    private void Awake()
    {
        
    }
    void Start()
    {
        count = 0;
        rail = this;
        current = this;
        pObject[0].SetActive(false);
        pObject[1].SetActive(true);
        Camera.main.GetComponent<CameraController>().offSet = new Vector3(0, -2, -10);
        pTransform.GetComponent<PlayerMovement>().enabled = false;
        pTransform.GetComponent<Rigidbody>().isKinematic = true;

    }

    // Update is called once per frame
    void Update()
    {
        var step = speed * Time.deltaTime;
        pTransform.position = Vector3.MoveTowards(pTransform.position, railsPoints[count].position, step);
        if (Vector3.Distance(pTransform.position, railsPoints[count].position) < 0.3f && count != railsPoints.Count)
            count++;
        if (count == railsPoints.Count && canDecide == false)
        {
            pTransform.GetComponent<PlayerMovement>().enabled = true;
            pTransform.GetComponent<Rigidbody>().isKinematic = false;
            Camera.main.GetComponent<CameraController>().offSet = new Vector3(0, 2, -10);
            pObject[1].SetActive(false);
            pObject[0].SetActive(true);
            rail.enabled = false;
        }
        if (count == railsPoints.Count - 2 && canDecide == true)
        {
            buttoms.SetActive(true);
            if(buttoms.activeInHierarchy == true) 
            {
                if ((int)Input.GetAxisRaw("Horizontal") > 0)
                    ActiveButtons(0);
                if ((int)Input.GetAxisRaw("Horizontal") < 0)
                    ActiveButtons(1);
            }
        }
        if (count == railsPoints.Count && canDecide == true) 
        {
            nextRail[principalRoot].enabled = true;
            buttoms.SetActive(false);
            rail.enabled = false;
        }
    }

    public void ActiveButtons(int _index) 
    {
        // Several forks share the same buttons, which always call the first one: pass the choice to the active rail.
        if (current != null && current != this)
        {
            current.ActiveButtons(_index);
            return;
        }

        if (!enabled || _index >= nextRail.Length)
            return;

        nextRail[_index].enabled = true;
        rail.enabled = false;
        buttoms.SetActive(false);
    }
    

}
