using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;

public class ShowTrackingStatus : MonoBehaviour {
    private ObserverBehaviour mObserverBehaviour;

    // Start is called before the first frame update
    void Start() {
        mObserverBehaviour = GetComponent<ObserverBehaviour>();

        if (mObserverBehaviour != null) { 
            mObserverBehaviour.OnTargetStatusChanged += OnStatusChanged;
        }
    }

    void OnStatusChanged(ObserverBehaviour b, TargetStatus status) {
        Debug.LogFormat("Status is: {0}, statusInfo is: {1}", status.Status, status.StatusInfo);

        if (status.Status != Status.NO_POSE) {
            Debug.Log("I'm tracking!");
            Debug.Log(transform.position); // Print our position
        }
        else {
            Debug.Log("Stopped tracking ... too bad!");
        }
    }

    void OnDestroy() {
        if (mObserverBehaviour) {
            mObserverBehaviour.OnTargetStatusChanged -= OnStatusChanged;
        }
    }
}
