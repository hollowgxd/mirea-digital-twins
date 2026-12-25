using UnityEngine;
public class LightSwitch:MonoBehaviour{
    public Light bulb;
    public void Toggle(){bulb.enabled=!bulb.enabled;}
}
