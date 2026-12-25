using UnityEngine;
public class Views : MonoBehaviour {
    public Camera[] displays;
    void Start() {
        for(int i=1;i<Display.displays.Length && i<displays.Length;i++)Display.displays[i].Activate();
    }
    void Update() {
        for(int i=0;i<displays.Length;i++)
            if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) {
                int old=displays[i].targetDisplay;
                foreach(var c in displays)if(c.targetDisplay==0){ c.targetDisplay=old;break; }
                displays[i].targetDisplay=0;
            }
    }
}
