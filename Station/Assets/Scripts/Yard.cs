using UnityEngine;
public class Yard:MonoBehaviour{
    public Rigidbody dozer,truck;
    public Transform boom,jib,cable,load;
    public Rigidbody[] rocks;
    public float arm=0,turn=0,reach=1;
    public int pours;
    public void Move(float push,float bed,float tilt,float slew,float raise,float dt){
        Vector3 d=dozer.position;
        d.x=Mathf.Clamp(d.x+push*2f*dt,9,15);dozer.MovePosition(d);
        Vector3 t=truck.position;
        t.z=Mathf.Clamp(t.z+bed*2f*dt,8,15);truck.MovePosition(t);
        arm=Mathf.Clamp(arm+tilt*24*dt,-25,24);boom.localRotation=Quaternion.Euler(0,0,arm);
        turn=Mathf.Repeat(turn+slew*55*dt,360);jib.localRotation=Quaternion.Euler(0,turn,0);
        reach=Mathf.Clamp(reach+raise*1.2f*dt,.7f,4f);
        cable.localPosition=new Vector3(-3.2f,-reach*.5f,0);cable.localScale=new Vector3(.045f,reach,.045f);
        load.localPosition=new Vector3(-3.2f,-reach-.32f,0);
    }
    public void Dump(){
        foreach(var r in rocks)if(r.isKinematic){r.transform.SetParent(null,true);r.isKinematic=false;}
        pours++;
    }
    int Dir(KeyCode a,KeyCode b){return (Input.GetKey(a)?1:0)-(Input.GetKey(b)?1:0);}
    void Update(){if(Input.GetKeyDown(KeyCode.G) && pours==0)Dump();}
    void FixedUpdate(){
        Move(Dir(KeyCode.Alpha1,KeyCode.Alpha2),Dir(KeyCode.Alpha3,KeyCode.Alpha4),
             Dir(KeyCode.Alpha5,KeyCode.Alpha6),Dir(KeyCode.Alpha7,KeyCode.Alpha8),
             Dir(KeyCode.Alpha9,KeyCode.Alpha0),Time.fixedDeltaTime);
    }
}
