using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
public static partial class CityBuild {
    static void Block(float x,float z,int floors,string wall){
        var p=Node("Building "+floors,V(x,0,z));
        float h=2.3f*floors+.5f;
        Box(p,"Facade",0,h/2,0,5.7f,h,4.7f,wall,true);
        Box(p,"Fascia",0,h+.08f,0,5.9f,.22f,4.9f,white);
        Box(p,"Roof",0,h+.24f,0,5.72f,.22f,4.65f,dark);
        Box(p,"Plant",-.9f,h+.6f,.2f,1.6f,.6f,1.6f,"8AA2A3");
        for(int i=0;i<floors;i++){
            for(int j=-1;j<2;j++){
                if(i==0 && j==0)continue;
                Box(p,"Window",j*1.72f,1.57f+2.3f*i,-2.36f,1.12f,1.19f,.055f, (i+j)%3==0?"F6DA98":"36556A");
                Box(p,"Sill",j*1.72f,.96f+2.3f*i,-2.4f,1.23f,.08f,.18f,white);
            }
            for(int j=0;j<2;j++)Box(p,"East glass",2.86f,1.55f+2.3f*i,j*2.15f-1,.04f,1.15f,1.4f,"435D70");
        }
        Box(p,"Door",0,1.14f,-2.39f,1.28f,2.28f,.12f,dark);
        Box(p,"Canopy",0,2.5f,-2.72f,2.6f,.14f,.98f,wall==teal?yellow:teal);
    }
    static void Tree(float x,float z,int i){
        var p=Node("Linden",V(x,0,z));
        Box(p,"Trunk",0,1,0,.24f,2,.24f,brown,true);
        float s=1.35f+(i%3)*.24f;
        Shape(p,"Crown",V(0,2.2f,0),V(s,2.1f,s),i%2==0?"438F74":"79A353",false,PrimitiveType.Sphere);
    }
    static void CityBase(){
        Lamp(null,"Sun",LightType.Directional,V(1,12,-5),V(53,-32,0),"FFF1D6",.88f);
        Box(null,"Island",0,-.6f,0,62,1.2f,42,"95B685",true);
        Box(null,"Main Street",0,.012f,-4,62,.025f,5.4f,"495868");
        Box(null,"West Street",-4,.012f,2,5.4f,.026f,36,"495868");
        for(int x=-30;x<=30;x+=3)if(Mathf.Abs(x+4)>3)Box(null,"Divider",x,.034f,-4,1.6f,.014f,.11f,white);
        for(int z=-14;z<20;z+=3)if(Mathf.Abs(z+4)>3)Box(null,"Divider",-4,.035f,z,.11f,.014f,1.6f,white);
        for(int x=-2;x<=2;x++)Box(null,"Crossing",.05f,.042f,-4+x*.95f,1.6f,.02f,.43f,white);
        for(int j=0;j<2;j++){
            float z=-4+(j==0?1:-1)*3.49f;
            Box(null,"Walk",12.5f,.045f,z,27,.09f,1.53f,"D3C7AF");
            Box(null,"Walk",-18,.045f,z,22,.09f,1.53f,"D3C7AF");
        }
        Box(null,"Track bed",0,.05f,-17,62,.1f,3.1f,"8E9189");
        for(int x=-30;x<=30;x++)Box(null,"Sleeper",x,.14f,-17,.25f,.12f,2.7f,"6C5949");
        for(int f=-1;f<=1;f+=2)Box(null,"Rail",0,.22f,-17+f*.79f,62,.14f,.095f,"384455");
        Box(null,"Platform",0,.26f,-14.5f,14,.52f,1.85f,"D9D0BD",true);
        for(int i=0;i<4;i++)Box(null,"Column",-5.1f+i*3.4f,1.9f,-14.6f,.16f,3,.16f,dark,true);
        Box(null,"Shelter",0,3.42f,-14.5f,13,.24f,2.25f,teal,true);
        int k=0;
        foreach(float x in new float[]{-25,-16,5,14,23}){
            Block(x,3.1f,x==5?2:(k%3)+2,new[]{white,"D59368",teal,"C57959","EDD09B"}[k]);
            if(x<0||x>9)Block(x,-10.65f,2+k%2,k%2==0?"DABBA2":"789AA4");
            if(x<0)Block(x,13,4+k,"C4CBB5");
            k++;
        }
        for(int n=0;n<6;n++)Tree(-28+3.68f*n,7.8f,n);
        for(int n=0;n<9;n++)Tree(-28+6.85f*n,-.48f,n);
        for(int n=0;n<4;n++)Tree(1.2f+n*1.58f,10.5f+(n%2)*2.8f,n);
        for(int n=0;n<4;n++)Tree(-1+n*2.9f,-10.7f,n);
        Box(null,"Plaza",3,.04f,14,6,.08f,9,"CDC6AD");
        Shape(null,"Pool",V(3,.23f,15),V(4.5f,.23f,4.5f),white,true,PrimitiveType.Cylinder);
        Shape(null,"Water",V(3,.48f,15),V(4.15f,.03f,4.15f),"45B7CF",false,PrimitiveType.Cylinder);
        Box(null,"Monument",3,1.34f,15,.8f,1.85f,.8f,teal,true).Rotate(0,45,0);
        Shape(null,"Globe",V(3,2.56f,15),Vector3.one*1.3f,yellow,false,PrimitiveType.Sphere);
    }
    static Route RouteObject(string name,Route.Kind kind,Vector3 a,Vector3 b,float seconds,float shift){
        var t=Node(name,a);var rb=Body(t,true);var r=t.gameObject.AddComponent<Route>();
        r.kind=kind;r.a=a;r.b=b;r.seconds=seconds;r.offset=shift;t.position=r.Position(0);return r;
    }
    static void Wheels(Transform t,float dx,float dz,float h,float radius){
        foreach(var x in new[]{-dx,dx})foreach(var z in new[]{-dz,dz}){
            var s=Shape(t,"Wheel",V(x,h,z),V(radius*2,.16f,radius*2),"243340",false,PrimitiveType.Cylinder);
            s.Rotate(90,0,0);
        }
    }
    static Route Vehicles(){
        for(int i=0;i<6;i++){
            bool forward=i%2==0;float z=forward?-5.25f:-2.75f;float l=forward?-33:33;
            var t=RouteObject("Taxi",Route.Kind.Car,V(l,.08f,z),V(-l,.08f,z),12,i*1.9f+.25f).transform;
            if(!forward)t.Rotate(0,180,0);
            string body=i%3==0?yellow:i%3==1?red:teal;
            Box(t,"Chassis",0,.55f,0,3.15f,.55f,1.48f,body,true);
            Box(t,"Glass",-.17f,1.02f,0,1.78f,.56f,1.24f,"3D6375");
            Box(t,"Roof",-.17f,1.35f,0,1.86f,.1f,1.34f,body);
            for(int j=-1;j<=1;j+=2)Box(t,"Headlamp",1.588f,.55f,j*.47f,.05f,.21f,.31f,white);
            Wheels(t,.98f,.7f,.34f,.34f);
        }
        for(int i=0;i<5;i++){
            float z=i%2==0?-.8f:-7.42f;
            var r=RouteObject("Walker "+i,Route.Kind.Person,V(.25f,.1f,z),V(25,.1f,z),36,i*5.2f);var t=r.transform;
            Box(t,"Coat",0,.96f,0,.38f,.76f,.52f,i%2==0?red:teal,true);
            Shape(t,"Head",V(0,1.53f,0),Vector3.one*.42f,"D99867",false,PrimitiveType.Sphere);
            r.legs=new Transform[2];
            for(int j=0;j<2;j++){var leg=Node("Hip",V(0,.62f,.13f-j*.26f),t);r.legs[j]=leg;Box(leg,"Leg",0,-.3f,0,.17f,.6f,.17f,dark);}
        }
        var train=RouteObject("Tram",Route.Kind.Train,V(-40,.29f,-17),V(40,.29f,-17),20,0);
        foreach(float x in new[]{-3.63f,3.63f}){
            var t=Node("Carriage",V(x,0,0),train.transform);
            Box(t,"Cabin",0,1.6f,0,7,2.2f,2.36f,white,true);
            Box(t,"Stripe",0,1.05f,0,7.05f,.44f,2.4f,red);
            Box(t,"Roof",0,2.77f,0,6.9f,.19f,2.39f,teal);
            for(int j=-2;j<=2;j++)Box(t,"Window",j*1.29f,2,0,1.04f,.93f,2.4f,"334D61");
            Box(t,"Windshield",3.51f,1.97f,0,.08f,1.14f,2,"435E70");
            Wheels(t,2.35f,.86f,.42f,.42f);
        }
        return train;
    }
    static void Town(){
        NewScene();CityBase();
        var map=Cam("Map",V(32,34,-53),V(0,1,0),21.25f);map.enabled=false;
        var player=Node("Player",V(4,.13f,-1.05f));
        var cc=player.gameObject.AddComponent<CharacterController>();cc.center=V(0,.9f,0);cc.height=1.8f;cc.radius=.29f;cc.stepOffset=.3f;
        var pc=player.gameObject.AddComponent<Walker>();pc.overview=map;
        var eye=Cam("Eyes",V(0,0,0),Vector3.forward);eye.transform.SetParent(player,false);eye.transform.localPosition=V(0,1.62f,0);eye.tag="MainCamera";pc.eye=eye;
        pc.street=Node("Return to city",V(5,.13f,-1.05f));
        Save("04_City");Shot(map,"04_city");
        Physics.SyncTransforms();
        Check(Physics.Raycast(V(5,1,-1),Vector3.forward,4,~0,QueryTriggerInteraction.Ignore),"04 facade blocks ray");
        var train=Vehicles();Save("06_Mobility");
        Check(Vector3.Distance(train.Position(8),train.Position(11.9f))<.001f && train.Position(5).x<-.01f && train.Position(15).x>.01f,"06 train arrives, stops 8..12 and leaves");
        var still=Cam("Audit",V(14,8,-30),V(0,1.5f,-15.5f),6.5f);
        foreach(float time in new[]{5f,10f,15f}){
            train.transform.position=train.Position(time);Shot(still,"06_t"+(int)time);
        }
        train.transform.position=train.Position(0);Object.DestroyImmediate(still.gameObject);
        Interior(pc);Construction(pc);
    }
}
