using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.Linq;
public static partial class CityBuild {
    static void Construction(Walker prior){
        var pc=Object.FindObjectOfType<Walker>();
        var site=Node("Construction site",V(0,0,0));
        var yard=site.gameObject.AddComponent<Yard>();pc.yard=yard;
        pc.site=Node("Site camera point",V(17,.15f,6.1f));
        Box(site,"Sand",17,.017f,13,20,.034f,12.5f,"CCAE75");
        for(int i=0;i<11;i++){
            Box(site,"Fence stake",7.5f+i*1.9f,.68f,19,.14f,1.36f,.16f,dark,true);
            if(i<10)Box(site,"Fence section",8.45f+i*1.9f,.82f,19,1.9f,.54f,.16f,i%2==0?white:red,true);
        }
        var dozer=Node("Bulldozer",V(10,.12f,8.85f),site);yard.dozer=Body(dozer,true);
        Box(dozer,"Hull",0,.76f,0,2.52f,.83f,1.92f,yellow,true);
        Box(dozer,"Operator",-.49f,1.6f,0,1.22f,1.16f,1.54f,dark,true);
        Box(dozer,"Roof",-.49f,2.23f,0,1.45f,.13f,1.84f,yellow);
        Box(dozer,"Blade",1.63f,.55f,0,.17f,1.06f,2.53f,red,true);
        Wheels(dozer,.83f,.94f,.42f,.5f);
        for(int i=0;i<7;i++){
            var block=Box(site,"Brick",12.35f+(i%2)*.5f,.33f,8.05f+(i/2)*.49f,.42f,.5f,.42f,brown,true);
            Body(block,false,.65f);
        }
        var truck=Node("Tipper",V(19,.1f,13.2f),site);yard.truck=Body(truck,true);
        Box(truck,"Floor",0,.78f,0,3.1f,.32f,3.75f,dark,true);
        Box(truck,"Cab",0,1.14f,-2.62f,2.94f,1.76f,1.46f,red,true);
        Box(truck,"Glass",0,1.65f,-2.64f,2.96f,.71f,1.48f,glass);
        Box(truck,"Cab roof",0,2.09f,-2.64f,3,.13f,1.54f,red);
        for(int j=-1;j<=1;j+=2){
            Box(truck,"Side",1.5f*j,1.4f,0,.15f,1.08f,3.8f,yellow,true);
            Box(truck,"End",0,1.4f,1.8f*j,3,1.08f,.15f,yellow,true);
            for(float q=-2.5f;q<2;q+=1.86f)Shape(truck,"Wheel",V(j*1.39f,.48f,q),V(.96f,.22f,.96f),dark,false,PrimitiveType.Cylinder).Rotate(0,0,90);
        }
        var ex=Node("Excavator",V(14,0,13.2f),site);
        Box(ex,"Treads",0,.51f,0,3.55f,.81f,2.1f,dark,true);
        Box(ex,"Body",0,1.21f,0,3.23f,.86f,2.3f,yellow,true);
        Box(ex,"Cab",-.8f,2.15f,0,1.53f,1.31f,1.82f,"385E71",true);
        Box(ex,"Cab roof",-.8f,2.88f,0,1.74f,.16f,2.1f,yellow);
        yard.boom=Node("Pivot",V(.41f,1.58f,0),ex);
        Box(yard.boom,"Long arm",1.22f,1.68f,0,4.23f,.46f,.48f,yellow,true).Rotate(0,0,54);
        Box(yard.boom,"Forearm",3.39f,2.92f,0,2.45f,.33f,.46f,red,true).Rotate(0,0,-21);
        var shovel=Node("Bucket",V(4.59f,2.2f,0),yard.boom);
        Box(shovel,"Bucket heel",.62f,0,0,.2f,.97f,1.45f,dark);
        Box(shovel,"Bucket top",0,.49f,0,1.4f,.18f,1.43f,dark);
        var pebbles=new List<Rigidbody>();
        for(int i=0;i<12;i++){
            var t=Shape(shovel,"Stone "+i,V((i%3-1)*.35f,-.44f+(i/6)*.36f,((i/3)%2-.5f)*.38f),Vector3.one*.32f,i%2==0?"885539":"BC764F",true,PrimitiveType.Sphere);
            var rb=Body(t,true,.25f);rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            pebbles.Add(rb);
        }
        yard.rocks=pebbles.ToArray();
        var crane=Node("Crane",V(24,0,15.8f),site);
        Box(crane,"Base",0,.48f,0,2.66f,.96f,2.6f,dark,true);
        for(int j=0;j<8;j++){
            Box(crane,"Mast",0,1.45f+j,0,.63f,.99f,.64f,j%2==0?yellow:white,true);
            Box(crane,"Brace",0,1.45f+j,-.34f,.13f,1.06f,.12f,brown).Rotate(0,0,j%2==0?33:-33);
        }
        yard.jib=Node("Slew",V(0,9.24f,0),crane);
        Box(yard.jib,"Jib",-1,0,0,7,.42f,.54f,yellow,true);
        Box(yard.jib,"Ballast",1.9f,-.36f,0,1.2f,.81f,.82f,dark);
        yard.cable=Box(yard.jib,"Cable",-3.2f,-.5f,0,.045f,1,.045f,dark);
        yard.load=Box(yard.jib,"Load",-3.2f,-1.32f,0,.9f,.59f,.83f,red,true);
        Save("12_Yard");
        var cam=Cam("Audit",V(7.5f,16.9f,30.5f),V(17.37f,2.85f,13.3f),7.64f);
        Shot(cam,"12_site");
        var prev=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
        var brick=GameObject.Find("Brick").transform;float start=brick.position.x;
        try{
            Physics.SyncTransforms();
            yard.Dump();
            for(int i=0;i<80;i++){yard.Move(1,0,0,1,1,.02f);Physics.SyncTransforms();Physics.Simulate(.02f);}
            int n=yard.rocks.Count(r=>Mathf.Abs(r.position.x-19)<1.44f && Mathf.Abs(r.position.z-13.2f)<1.71f && r.position.y>1.0f && r.position.y<2.2f);
            log.Add("12 stones in bed = "+n+"/12; blade delta X = "+(yard.dozer.position.x-10).ToString("F2")+"; brick delta X = "+(brick.position.x-start).ToString("F2"));
            Check(n>=10,"12 gravity and container collisions");
            Check(brick.position.x>start+.3f,"12 blade moves load");
            Check(yard.turn>70 && yard.reach>2,"12 crane rotation and cable adjustment");
            Shot(cam,"12_loaded");
            yard.Move(0,1,1,0,0,1);Physics.Simulate(.02f);
            Check(yard.truck.position.z>14 && yard.arm>15,"12 truck and excavator controls");
        }finally{Physics.simulationMode=prev;}
        Object.DestroyImmediate(cam.gameObject);
    }
}
