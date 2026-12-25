using UnityEngine;
public class Move : MonoBehaviour {
    public void Apply(Vector3 way,float dt){
        transform.position += Vector3.ClampMagnitude(way,1f)*dt*2;
    }
    void Update(){
        float y=(Input.GetKey(KeyCode.E)?1:0)-(Input.GetKey(KeyCode.Q)?1:0);
        Apply(new Vector3(Input.GetAxisRaw("Horizontal"),y,Input.GetAxisRaw("Vertical")),Time.deltaTime);
    }
}
