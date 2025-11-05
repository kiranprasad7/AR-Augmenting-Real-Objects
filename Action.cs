using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Action : MonoBehaviour {
    public GameObject TheAdventurerBlake;
    private Animator animator;
    public float trigger = 0.28f;
    public AudioSource audioSource;

    // Start is called before the first frame update
    void Start() 
    {
        // Get the renderer attached to this GameObject.
    }

    // Update is called once per frame
    void Update() 
    {
        Vector3 myPosition = transform.position;
        
        Vector3 imageTargetPosition = TheAdventurerBlake.transform.position;

        if (Vector3.Distance(myPosition, imageTargetPosition) < trigger)
        {
            animator = GetComponent<Animator>();
            animator.Play("pistol shooting with recoil");
        }
        else if (Vector3.Distance(myPosition, imageTargetPosition) > trigger)
        {
            audioSource.Play();
            animator = GetComponent<Animator>();
            animator.Play("idle");
        }
    }
}