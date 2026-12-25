using UnityEngine;
public class Rotate : MonoBehaviour {
    public void Apply(Vector3 turn, float dt){
        transform.Rotate(turn*dt*60,Space.Self);
    }
    void Update(){
        Apply(new Vector3(Axis(KeyCode.I,KeyCode.K),Axis(KeyCode.J,KeyCode.L),Axis(KeyCode.U,KeyCode.O)),Time.deltaTime);
    }
    int Axis(KeyCode a,KeyCode b){return (Input.GetKey(a)?1:0)-(Input.GetKey(b)?1:0);}
}
