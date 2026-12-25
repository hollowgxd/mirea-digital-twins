using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;
public static partial class CityBuild {
    static Portal Gate(Vector3 pos,Transform target,bool inward){
        var t=Node(inward?"Gateway in":"Gateway out",pos);
        Box(t,"Post",-1,1.35f,0,.19f,2.7f,.28f,yellow,true);
        Box(t,"Post",1,1.35f,0,.19f,2.7f,.28f,yellow,true);
        Box(t,"Beam",0,2.74f,0,2.25f,.2f,.32f,yellow,true);
        Box(t,"Mat",0,.055f,0,1.85f,.1f,1.05f,"1CBAAE");
        var c=t.gameObject.AddComponent<BoxCollider>();c.isTrigger=true;
        c.center=V(0,1.28f,0);c.size=V(1.76f,2.56f,.66f);
        var p=t.gameObject.AddComponent<Portal>();p.exitPoint=target;p.intoRoom=inward;
        return p;
    }
    static void Furniture(Transform p,Vector3 where,bool desk){
        var t=Node(desk?"Table":"Chair",where,p);
        float h=desk?1.04f:.49f, w=desk?3.7f:.77f,d=desk?1.57f:.75f;
        Box(t,"Deck",0,h,0,w,.14f,d,desk?brown:teal,true);
        foreach(int i in new[]{-1,1})foreach(int j in new[]{-1,1})
            Box(t,"Leg",i*(w/2-.1f),h/2,j*(d/2-.1f),.1f,h,.1f,dark,true);
        if(!desk)Box(t,"Back",0,.95f,-.32f,w,.87f,.1f,teal,true);
        var rb=Body(t,false,desk?12:3);
        rb.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;
    }
    static Rigidbody Item(Transform p,Vector3 where,string color,bool cabinet=false){
        var item=Shape(p,"Parcel",where,V(.27f,.24f,.27f),color,true);
        var rb=Body(item,false,.12f);item.gameObject.AddComponent<Movable>().inCabinet=cabinet;
        return rb;
    }
    static void Interior(Walker pc){
        var p=Node("Studio",V(70,0,0));
        pc.inside=Node("Arrive inside",V(0,.12f,-3.15f),p);
        var a=Gate(V(5,.1f,.10f),pc.inside,true);
        var b=Gate(V(67,0,-4.52f),pc.street,false);
        Box(p,"Floor",0,-.12f,0,12.4f,.24f,10.4f,"CCB28C",true);
        for(int i=-5;i<=5;i++)Box(p,"Plank",i,.001f,0,.013f,.003f,10,"AD8E6C");
        Box(p,"Wall",0,2.28f,5,12,.56f+4,.22f,"E7D7BF",true);
        foreach(int i in new[]{-1,1})Box(p,"Wall",i*6,2.27f,0,.22f,4.54f,10,"CBD7C9",true);
        Box(p,"Exterior",0,2.25f,-5,12,4.5f,.22f,"9FBBB9",true);
        Box(p,"Clerestory",0,4.6f,0,12,.1f,10,"F1EAD6",true);
        Box(p,"Glass",1.24f,2.42f,4.84f,3.54f,2.6f,.06f,glass);
        Box(p,"Frame",1.24f,2.42f,4.78f,.11f,2.65f,.07f,white);
        var bulb=Lamp(p,"Ceiling light",LightType.Point,V(-.4f,3.8f,1.15f),Vector3.zero,"FFD692",2.5f,10);
        var switcher=Box(p,"Light switch",3.5f,1.55f,4.77f,.24f,.35f,.2f,red,true).gameObject.AddComponent<LightSwitch>();
        switcher.bulb=bulb;pc.lightSwitch=switcher;
        Shape(p,"Lampshade",V(-.4f,4.1f,1.15f),V(.9f,.16f,.9f),yellow,false,PrimitiveType.Cylinder);
        Furniture(p,V(0,.01f,1.25f),true);Furniture(p,V(-1,.01f,-.3f),false);
        Furniture(p,V(1.1f,.01f,-.3f),false);Furniture(p,V(-4.3f,.01f,.55f),false);
        var cabinet=Node("Cabinet",V(-3.3f,0,3.97f),p);
        foreach(int j in new[]{-1,1})Box(cabinet,"Side",j,1.54f,0,.12f,3.08f,1.1f,brown,true);
        foreach(float y in new[]{.1f,1.1f,2.15f,3.1f})Box(cabinet,"Shelf",0,y,0,2,.1f,1.1f,"8B5C40",true);
        Box(cabinet,"Back",0,1.6f,.54f,2,3,.12f,"764936",true);
        var stored=Item(cabinet,V(.2f,1.28f,-.16f),red,true);
        Item(cabinet,V(-.3f,2.33f,0),yellow,true);
        Item(p,V(-2.87f,.14f,.22f),yellow);
        var papers=new[]{Item(p,V(-.56f,1.24f,1.25f),white),Item(p,V(.28f,1.24f,1.4f),red),Item(p,V(.77f,1.24f,1.33f),yellow)};
        Save("08_Portal");
        Check(a.exitPoint==pc.inside && b.exitPoint==pc.street && a.GetComponent<Collider>().isTrigger && b.GetComponent<Collider>().isTrigger,"08 paired trigger gates with separate landing points");
        pc.Travel(pc.inside,true);
        Check(pc.indoors && Vector3.Distance(pc.transform.position,pc.inside.position)<.01f,"08 player transfer to room");
        pc.transform.SetPositionAndRotation(pc.street.position,pc.street.rotation);pc.indoors=false;
        var view=Cam("Room camera",V(68.9f,2.4f,-4.65f),V(70,1.65f,2.7f));view.fieldOfView=61;
        Shot(view,"08_lit");switcher.Toggle();Shot(view,"08_dark");
        Check(!bulb.enabled,"08 wall switch off");switcher.Toggle();Check(bulb.enabled,"08 wall switch on");
        Object.DestroyImmediate(view.gameObject);
        var room=p.gameObject.AddComponent<RoomMechanisms>();pc.room=room;
        room.papers=papers;
        room.door=Node("Entry pivot",V(3.88f,0,4.6f),p);
        Box(room.door,"Door",.89f,1.56f,0,1.78f,3.1f,.14f,"468A87",true);
        Box(room.door,"Lever",1.47f,1.37f,-.13f,.26f,.12f,.1f,yellow);
        room.cabinet=Node("Hinge",V(-1,0,-.62f),cabinet);
        Box(room.cabinet,"Panel",1,1.61f,0,2.02f,3.05f,.1f,"956045",true);
        Box(room.cabinet,"Handle",1.7f,1.53f,-.08f,.1f,.36f,.1f,yellow);
        var blades=new List<Transform>();
        for(int j=0;j<10;j++)blades.Add(Box(p,"Blind",1.24f,1.24f+j*.261f,4.63f,3.54f,.24f,.055f,white,true));
        room.slats=blades.ToArray();
        Box(p,"Base",0,1,3.07f,.13f,2,.16f,dark,true);
        Box(p,"Foot",0,.08f,3.07f,.74f,.16f,.64f,dark,true);
        room.fan=Node("Rotor",V(0,1.9f,2.9f),p);
        for(int i=0;i<4;i++){
            var o=Node("Hub",Vector3.zero,room.fan);o.Rotate(0,0,90*i);
            Box(o,"Blade",0,.42f,0,.23f,.72f,.08f,teal);
        }
        Shape(room.fan,"Rotor cap",Vector3.zero,Vector3.one*.36f,yellow,true,PrimitiveType.Sphere);
        Save("10_Mechanisms");
        Check(!stored.GetComponent<Movable>().CanLift(room),"10 cabinet closed; item blocked");
        view=Cam("Review",V(69.7f,2.15f,-3.95f),V(70,1.83f,3.4f));view.fieldOfView=55;
        Shot(view,"10_closed");
        room.doorTarget=room.cabinetTarget=room.openBlinds=room.running=true;
        for(int i=0;i<50;i++)room.Advance(.02f);
        Check(stored.GetComponent<Movable>().CanLift(room) && room.blindAngle>84 && room.doorAngle>89,"10 open doors and blinds; access granted");
        var before=papers[1].position;
        var prev=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        try{
            Physics.SyncTransforms();
            for(int i=0;i<30;i++){room.Wind();Physics.Simulate(.02f);}
            log.Add("10 parcel delta z = "+(papers[1].position.z-before.z).ToString("F3")+" m");
            Check(papers[1].position.z<before.z-.35f,"10 parcel displaced by fan in 0.6 s");
            Shot(view,"10_open");
        }finally{Physics.simulationMode=prev;}
        Object.DestroyImmediate(view.gameObject);
        EditorSceneManager.OpenScene(root+"10_Mechanisms.unity");
    }
}
