using UnityEngine;
public class Movable : MonoBehaviour {
    public bool inCabinet;
    public bool CanLift(RoomMechanisms room){
        return !inCabinet || (room!=null && room.CabinetOpen);
    }
}
