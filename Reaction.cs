using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reaction : MonoBehaviour {
    public GameObject Bear;
    private Animator animator;
    public float trigger = 0.28f;

    // Start is called before the first frame update
    void Start() 
    {
        // Get the renderer attached to this GameObject.
    }

    // Update is called once per frame
    void Update() 
    {
        Vector3 myPosition = transform.position;
        
        Vector3 imageTargetPosition = Bear.transform.position;

        if (Vector3.Distance(myPosition, imageTargetPosition) < trigger)
        {
            animator = GetComponent<Animator>();
            animator.Play("Bear_Death");
        }
        else if (Vector3.Distance(myPosition, imageTargetPosition) > trigger)
        {
            animator = GetComponent<Animator>();
            animator.Play("Combat Idle");
        }
    }
}