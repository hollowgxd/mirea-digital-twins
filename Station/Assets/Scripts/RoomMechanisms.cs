using UnityEngine;
public class RoomMechanisms : MonoBehaviour {
    public Transform fan,door,cabinet;
    public Transform[] slats;
    public Rigidbody[] papers;
    public bool running,doorTarget,cabinetTarget,openBlinds;
    public float doorAngle,cabinetAngle,blindAngle;
    public bool CabinetOpen{ get {return cabinetAngle>=75;} }
    public void Advance(float dt){
        doorAngle=Mathf.MoveTowards(doorAngle,doorTarget?90:0,110*dt);
        cabinetAngle=Mathf.MoveTowards(cabinetAngle,cabinetTarget?95:0,110*dt);
        blindAngle=Mathf.MoveTowards(blindAngle,openBlinds?85:0,135*dt);
        door.localRotation=Quaternion.Euler(0,doorAngle,0);
        cabinet.localRotation=Quaternion.Euler(0,cabinetAngle,0);
        foreach(var s in slats)s.localRotation=Quaternion.Euler(blindAngle,0,0);
        if(running)fan.Rotate(0,0,700*dt,Space.Self);
    }
    public void Wind(){
        if(!running)return;
        foreach(Rigidbody p in papers) {
            if(p.isKinematic)continue;
            var rel=p.worldCenterOfMass-fan.position;
            if(rel.z<0 && rel.z>-4 && Mathf.Abs(rel.x)<1.9f && Mathf.Abs(rel.y)<1.5f)
                p.AddForce(new Vector3(1,2,-14),ForceMode.Acceleration);
        }
    }
    void FixedUpdate(){Advance(Time.fixedDeltaTime);Wind();}
}
