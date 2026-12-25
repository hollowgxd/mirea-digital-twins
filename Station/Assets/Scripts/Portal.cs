using UnityEngine;
public class Portal : MonoBehaviour {
    public Transform exitPoint;
    public bool intoRoom;
    private void OnTriggerEnter(Collider other){
        var walker=other.GetComponent<Walker>();
        if(walker!=null && exitPoint!=null)walker.Travel(exitPoint,intoRoom);
    }
}
