using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class Route : MonoBehaviour {
    public enum Kind {Car,Person,Train}
    public Kind kind;
    public Vector3 a,b;
    public float seconds=10,offset;
    public Transform[] legs;
    Rigidbody body;
    void Awake(){body=GetComponent<Rigidbody>();}
    // Полный цикл поезда: 8 с прибытие, 4 с остановка, 8 с отъезд.
    public Vector3 Position(float time){
        float t=Mathf.Repeat(time+offset,seconds)/seconds;
        if(kind==Kind.Train){
            float f=t<.4f?.5f*(1-Mathf.Pow(1-t/.4f,2)):
                    t<.6f?.5f:.5f+.5f*Mathf.Pow((t-.6f)/.4f,2);
            return Vector3.Lerp(a,b,f);
        }
        if(kind==Kind.Person)t=Mathf.PingPong(2*t,1);
        return Vector3.Lerp(a,b,t);
    }
    void FixedUpdate(){
        var p=Position(Time.fixedTime);body.MovePosition(p);
        if(kind==Kind.Person){
            bool back=Mathf.Repeat(Time.fixedTime+offset,seconds)>=.5f*seconds;
            body.MoveRotation(Quaternion.Euler(0,back?180:0,0));
            for(int i=0;i<legs.Length;i++)
                legs[i].localRotation=Quaternion.Euler(0,0,(i==0?1:-1)*25*Mathf.Sin(9*Time.fixedTime+offset));
        }
    }
}
