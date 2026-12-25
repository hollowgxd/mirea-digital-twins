using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class Walker:MonoBehaviour{
    public Camera eye,overview;
    public Transform street,inside,site;
    public RoomMechanisms room;
    public Yard yard;
    public LightSwitch lightSwitch;
    public bool indoors;
    float pitch,yaw,cooldown;
    CharacterController body;
    Rigidbody held;
    bool map;
    void Awake(){body=GetComponent<CharacterController>();yaw=transform.eulerAngles.y;}
    void Start(){SetMap(false);}
    void SetMap(bool on){
        map=on;overview.enabled=on;eye.enabled=!on;
        Cursor.lockState=on?CursorLockMode.None:CursorLockMode.Locked;
        Cursor.visible=on;
    }
    public void Travel(Transform target,bool inRoom){
        if(!target||Time.time<cooldown)return;
        Release();
        var ctrl=GetComponent<CharacterController>();ctrl.enabled=false;
        transform.SetPositionAndRotation(target.position,target.rotation);
        ctrl.enabled=true;indoors=inRoom;pitch=0;yaw=target.eulerAngles.y;
        eye.transform.localRotation=Quaternion.identity;cooldown=Time.time+.45f;
    }
    void Release(){
        if(!held)return;
        held.isKinematic=false;
        var item=held.GetComponent<Movable>();if(item)item.inCabinet=false;
        held=null;
    }
    void Update(){
        if(Input.GetKeyDown(KeyCode.Tab))SetMap(!map);
        if(Input.GetKeyDown(KeyCode.Escape)){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        if(!map && Input.GetMouseButtonDown(0))Cursor.lockState=CursorLockMode.Locked;
        if(Input.GetKeyDown(KeyCode.F1))Travel(street,false);
        if(Input.GetKeyDown(KeyCode.F2))Travel(inside,true);
        if(Input.GetKeyDown(KeyCode.F3))Travel(site,false);
        if(map)return;
        if(Cursor.lockState==CursorLockMode.Locked){
            yaw+=Input.GetAxis("Mouse X")*2;
            pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-78,78);
        }
        transform.rotation=Quaternion.Euler(0,yaw,0);
        eye.transform.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 input=new Vector3(Input.GetAxis("Horizontal"),0,Input.GetAxis("Vertical"));
        body.Move((transform.TransformDirection(Vector3.ClampMagnitude(input,1))*(indoors?2.8f:5.5f)-Vector3.up*3)*Time.deltaTime);
        if(indoors && room){
            if(Input.GetKeyDown(KeyCode.F))room.running=!room.running;
            if(Input.GetKeyDown(KeyCode.R))room.cabinetTarget=!room.cabinetTarget;
            if(Input.GetKeyDown(KeyCode.T))room.doorTarget=!room.doorTarget;
            if(Input.GetKeyDown(KeyCode.B))room.openBlinds=!room.openBlinds;
        }
        if(Input.GetKeyDown(KeyCode.E)){
            if(held)Release();
            else if(Physics.Raycast(eye.transform.position,eye.transform.forward,out RaycastHit hit,3.8f,~0,QueryTriggerInteraction.Ignore)){
                var button=hit.collider.GetComponent<LightSwitch>();if(button)button.Toggle();
                var item=hit.collider.GetComponent<Movable>();
                if(item && item.CanLift(room)){held=item.GetComponent<Rigidbody>();held.isKinematic=true;}
            }
        }
        if(indoors && lightSwitch && Input.GetKeyDown(KeyCode.L))lightSwitch.Toggle();
    }
    void FixedUpdate(){
        if(held)held.MovePosition(eye.transform.position+eye.transform.forward*1.65f);
    }
    void OnControllerColliderHit(ControllerColliderHit hit){
        var b=hit.rigidbody;
        if(b && !b.isKinematic && Mathf.Abs(hit.moveDirection.y)<.45f)
            b.AddForceAtPosition(new Vector3(hit.moveDirection.x,0,hit.moveDirection.z)*1.4f,hit.point,ForceMode.Impulse);
    }
    void OnGUI(){
        string s=indoors?"E: взять / отпустить    L: свет    T: дверь    R: шкаф    F: вентилятор    B: жалюзи":
          "WASD: ходьба    Мышь: обзор    Tab: карта    F1: город    F2: комната    F3: площадка";
        GUI.Box(new Rect(12,12,Mathf.Min(740,Screen.width-24),32),s);
        if(yard && !indoors)GUI.Box(new Rect(12,50,Mathf.Min(790,Screen.width-24),32),"1/2: бульдозер    3/4: кузов    5/6: стрела    7/8: кран    9/0: груз    G: высыпать");
        if(!map)GUI.Label(new Rect(Screen.width*.5f-5,Screen.height*.5f-10,15,20),"+");
    }
}
