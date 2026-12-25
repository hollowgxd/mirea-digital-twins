using UnityEngine;
public class Resize : MonoBehaviour {
    public void Apply(Vector3 step,float dt){
        var s=transform.localScale + step*dt;
        for(int i=0;i<3;i++)s[i]=Mathf.Clamp(s[i],.2f,5);
        transform.localScale=s;
    }
    void Update(){
        var v=new Vector3(Input.GetKey(KeyCode.X)?1:0, Input.GetKey(KeyCode.Y)?1:0,Input.GetKey(KeyCode.Z)?1:0);
        Apply(Input.GetKey(KeyCode.LeftShift)?-v:v,Time.deltaTime);
    }
}
