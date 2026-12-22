using UnityEngine;
using static UnityEngine.Mathf;

public partial class StudioBuilder
{
    const string ink="26345A", navy="36487C", cream="FFF5DE", blue="456EFF", light="94D9FF",
                 wood="F6B573", oak="AF6945", gold="FFBB39", coral="FF6941", white="FFFFFF",
                 mint="52D6B2", teal="128478";
    static readonly string[] covers={blue,coral,cream,gold,teal,light,navy,mint};
    void Room() {
        Group("01 - Kabin");
        Box(0,-.24f,0,6.32f,.46f,6.32f,navy,.115f);
        Box(0,-.09f,0,6.29f,.21f,6.29f,oak,.07f);
        for(int i=0;i<16;i++) {
            float z=(i-7.5f)*.39f;
            float split=-2.5f+(i*7%15)*.35f;
            string c=new[]{"F2BB83","FBC891","F7C08B","FFD3A0"}[i%4];
            Box((split-3.12f)/2,.032f,z,3.115f+split,.078f,.388f,c,.012f);
            Box((split+3.12f)/2,.032f,z,3.115f-split,.078f,.388f,c,.012f);
        }
        Box(-.05f,1.96f,3.02f,6.24f,4.1f,.26f,"A4C8FF",.06f);
        Box(3.02f,1.96f,0,.26f,4.1f,6.3f,"C6DDFF",.06f);
        Box(-.05f,4.01f,3.02f,6.3f,.12f,.32f,"7098E5",.05f);
        Box(3.02f,4.01f,0,.32f,.12f,6.32f,"7098E5",.05f);
        Box(-3.12f,1.97f,3.02f,.15f,4.14f,.32f,"7098E5",.048f);
        Box(3.02f,1.97f,-3.11f,.32f,4.14f,.15f,"7098E5",.048f);
        Box(0,.19f,2.865f,6.1f,.26f,.09f,cream,.025f);
        Box(2.865f,.19f,0,.09f,.26f,6.1f,cream,.025f);
        Round(-.45f,.088f,-.64f,1.93f,.04f,"3659C3",-1,80);
        Round(-.45f,.114f,-.64f,1.84f,.02f,"608EFF",-1,80);
        Ring(-.45f,.129f,-.64f,1.68f,.023f,"C5EFFF",80);
        Ring(-.45f,.129f,-.64f,1.57f,.012f,"C5EFFF",80);

        Group("02 - Deniz");
        Local(V(-1.85f,2.55f,2.83f),V(-90,0,0),()=>{
            Round(0,0,0,1.025f,.14f,navy,-1,64);
            Round(0,.091f,0,.977f,.1f,cream,-1,64);
            Round(0,.146f,0,.83f,.02f,"!1486D3",-1,64);
            Ring(0,.15f,0,.83f,.048f,gold,64);
            for(int i=0;i<10;i++) {
                float a=i*PI/5;
                Ball(.913f*Cos(a),.14f,.913f*Sin(a),.032f,.017f,.032f,oak,10);
            }
            for(int i=0;i<5;i++)
                Ball(-.32f+i*.14f,.158f,.39f+.06f*Sin(i*2),.19f,.008f,.047f,"!47C9F5");
            for(int i=0;i<8;i++) {
                float x=-.43f+i*.112f;
                float z=-Sqrt(.66f-x*x);
                Rod(V(x,.17f,z),V(x+.056f*Cos(i),.17f,z+.13f+.15f*(i%3)),.035f,i%2==0?mint:teal);
            }
            for(int i=0;i<4;i++)Ring(.28f+.06f*Sin(i*4),.19f,.15f+i*.118f,.028f+.009f*i,.009f,"!CEFFFF",16);
        });
        Group("03 - Balik");
        Ball(-1.88f,2.52f,2.60f,.335f,.185f,.13f,"!FF8D20",24);
        Ball(-1.82f,2.52f,2.595f,.08f,.19f,.14f,"!FFF3CE");
        Ball(-2.05f,2.52f,2.59f,.055f,.17f,.122f,"!FFF3CE");
        Ball(-1.67f,2.56f,2.491f,.041f,.041f,.024f,ink);
        for(int i=-1;i<=1;i+=2) Local(V(-2.24f,2.52f+i*.064f,2.60f),V(0,0,-i*35),()=>Ball(0,0,0,.15f,.07f,.04f,"!FFAC20"));

        Group("04 - Calisma masasi");
        Box(.4f,1.14f,2.05f,3.72f,.17f,1.5f,wood,.065f);
        Box(.4f,1.036f,2.05f,3.56f,.08f,1.38f,oak,.03f);
        for(int i=0;i<2;i++)Box(-1.21f,.55f,1.55f+i*.98f,.145f,1,.145f,navy,.03f);
        Box(1.67f,.55f,2.06f,.88f,1,1.22f,cream,.04f);
        for(int j=0;j<3;j++) {
            Box(1.67f,.27f+.31f*j,1.43f,.80f,.275f,.06f,white,.024f);
            Box(1.67f,.27f+.31f*j,1.377f,.24f,.042f,.063f,navy,.02f);
        }
        Box(.24f,1.255f,2.38f,.7f,.06f,.37f,ink,.03f);
        Box(.24f,1.48f,2.42f,.16f,.5f,.14f,ink,.02f);
        Box(.24f,2.08f,2.28f,1.97f,1.19f,.15f,ink,.07f);
        Box(.24f,2.08f,2.198f,1.82f,1.025f,.025f,"!395DF3",.012f);
        // White angle brackets and slash on the monitor.
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            Rod(V(.24f+i*.438f,2.08f,2.16f),V(.24f+i*.224f,2.08f+j*.17f,2.16f),.038f,"!FFFFFF");
        Rod(V(.16f,1.83f,2.16f),V(.32f,2.33f,2.16f),.035f,"!7CF9FB");
        Box(.24f,1.535f,2.19f,.11f,.018f,.02f,white);
        Box(.24f,1.245f,1.71f,1.96f,.035f,.715f,navy,.015f);
        Box(.08f,1.288f,1.705f,1.16f,.064f,.47f,cream,.027f);
        for(int i=0;i<12;i++)for(int j=0;j<4;j++) {
            if(j==0&&i>=3&&i<=7)continue;
            Box(-.42f+i*.091f,1.34f,1.55f+.102f*j,.078f,.047f,.086f,i==11||i==0?blue:white,.009f);
        }
        Box(.035f,1.34f,1.55f,.44f,.047f,.086f,light,.009f);
        Ball(.93f,1.30f,1.72f,.108f,.075f,.163f,white);
        Box(.93f,1.374f,1.765f,.023f,.025f,.059f,ink);
        Round(-.99f,1.385f,1.68f,.131f,.32f,gold,.16f);
        Round(-.99f,1.55f,1.68f,.13f,.01f,"5F332C");
        Local(V(-1.15f,1.39f,1.68f),V(90,0,0),()=>Ring(0,0,0,.09f,.025f,gold,20));
        Plant(-1.05f,1.226f,2.44f,.45f,white);
        Box(1.762f,1.715f,2.207f,.627f,.975f,1.01f,ink,.047f);
        Box(1.762f,1.715f,1.685f,.568f,.906f,.05f,navy,.022f);
        for(int i=0;i<2;i++)Local(V(1.762f,1.512f+i*.403f,1.647f),V(90,0,0),()=>{
            Ring(0,0,0,.158f,.027f,"!5EEDFF",32);
            Round(0,0,0,.113f,.02f,ink);
            Round(0,0,0,.036f,.03f,"!9FAEFF");
        });
        Box(1.478f,2.21f,2.38f,.4f,.032f,.156f,light,.012f);

        Group("05 - Koltuk");
        Local(V(-.38f,0,.45f),V(0,23,0),()=>{
            for(int i=0;i<5;i++)Local(Vector3.zero,V(0,i*72,0),()=>{
                Rod(V(0,.34f,0),V(.48f,.237f,0),.046f,ink);
                Ball(.48f,.207f,0,.085f,.085f,.062f,ink);
            });
            Round(0,.487f,0,.088f,.48f,navy);
            Box(0,.75f,0,1.03f,.253f,.96f,"2251B5",.122f);
            Box(0,.83f,0,.975f,.157f,.9f,"659FFF",.075f);
            for(int i=-1;i<=1;i+=2) {
                Box(.51f*i,.966f,0,.069f,.44f,.09f,ink,.027f);
                Box(.51f*i,1.185f,0,.146f,.087f,.466f,ink,.04f);
            }
            Local(V(0,1.28f,-.427f),V(-10,0,0),()=>{
                Box(0,0,0,.975f,1.167f,.246f,"2546AA",.116f);
                Box(0,.078f,.061f,1,1,.195f,"4A80FA",.09f);
                Box(0,.298f,-.108f,.499f,.102f,.079f,navy,.034f);
                Box(0,-.357f,-.116f,.153f,.604f,.071f,ink,.03f);
            });
        });
        Group("06 - Kitaplik");
        Local(V(2.875f,0,-.58f),V(-0,90,0),()=>{
            // The bookcase faces the open side of the cabin.
            Box(0,1.245f,-.06f,2.05f,2.32f,.093f,oak);
            for(int i=-1;i<=1;i+=2)Box(.98f*i,1.24f,-.377f,.12f,2.31f,.734f,wood,.028f);
            for(int j=0;j<4;j++) {
                float y=.18f+.73f*j;
                Box(0,y,-.406f,2.09f,.12f,.815f,wood,.023f);
                if(j==3)break;
                for(int i=0;i<7;i++) {
                    float x=-.812f+i*.165f;
                    if(j==1)x=-x;
                    float h=.41f+.058f*((i+2*j)%4);
                    Box(x,y+.06f+h*.5f,-.45f,.151f,h,.53f,covers[(i+j*3)%8],.013f);
                    Box(x,y+.149f,-.72f,.111f,.025f,.015f,cream);
                    Box(x,y+.01f+h,-.72f,.122f,.021f,.015f,cream);
                }
                if(j==1)Plant(-.555f,y+.06f,-.44f,.37f,coral);
                else for(int i=0;i<3;i++) {
                    Box(.575f,y+.128f+i*.136f,-.46f,.574f,.122f,.508f,covers[7-i-j],.019f);
                    Box(.59f,y+.128f+i*.136f,-.719f,.52f,.064f,.015f,cream);
                }
            }
            Plant(-.53f,2.43f,-.415f,.75f,white);
            // Small retro radio.
            Box(.455f,2.703f,-.456f,.864f,.558f,.391f,coral,.063f);
            Box(.44f,2.76f,-.662f,.72f,.163f,.03f,ink,.015f);
            for(int i=0;i<9;i++)Box(.126f+i*.078f,2.76f,-.683f,.023f,.067f,.012f,i==6?gold:cream);
            for(int i=0;i<2;i++)Ball(.205f+i*.49f,2.557f,-.66f,.078f,.04f,.078f,cream);
            Rod(V(.73f,2.95f,-.46f),V(.966f,3.44f,-.46f),.018f,ink);
            Ball(.966f,3.44f,-.46f,.039f,.039f,.039f,ink);
            Box(-1.83f,2.87f,-.103f,1.315f,1.627f,.107f,navy,.031f);
            Box(-1.83f,2.87f,-.165f,1.194f,1.504f,.038f,cream);
            Box(-1.83f,2.897f,-.191f,1.02f,1.27f,.026f,"6AD1FF");
            Local(V(-1.695f,3.168f,-.215f),V(90,0,0),()=>Round(0,0,0,.21f,.022f,"!FFE054"));
            for(int j=0;j<3;j++)for(int i=0;i<18;i++)
                Box(-2.312f+i*.0566f,2.433f+j*.125f+.062f*Sin(.4f*i+1.7f*j),-.269f+j*.019f,.057f,.318f,.022f,new[]{navy,blue,teal}[j]);
        });
        Group("07 - Bitkiler");
        Plant(-2.37f,.074f,1.77f,1.37f,cream);
        Plant(2.177f,.074f,-2.304f,1.04f,coral);
        Box(.44f,3.188f,2.63f,2.53f,.112f,.505f,wood,.022f);
        for(int i=0;i<6;i++)Box(-.603f+i*.155f,3.45f,2.61f,.14f,.414f+.084f*(i%2),.32f,covers[7-i],.012f);
        Plant(1.322f,3.244f,2.593f,.49f,gold);
        // Brass trophy.
        Round(.665f,3.29f,2.63f,.146f,.09f,ink);
        Round(.665f,3.416f,2.63f,.052f,.18f,gold);
        Round(.665f,3.591f,2.63f,.061f,.224f,gold,.181f);
        for(int i=-1;i<=1;i+=2)Local(V(.665f+i*.142f,3.607f,2.63f),V(90,0,0),()=>Ring(0,0,0,.08f,.02f,gold,16));
        Group("08 - Kedi");
        Local(V(.345f,.125f,-1.247f),V(0,36,0),()=>{
            Ball(.174f,.218f,0,.554f,.26f,.375f,"FF913C",24);
            for(int i=0;i<3;i++)Ball(.106f+i*.164f,.264f,0,.069f,.219f-i*.014f,.369f-i*.02f,"E36A28");
            Ball(-.296f,.273f,-.122f,.34f,.306f,.309f,"FFA14F",24);
            for(int i=-1;i<=1;i+=2) {
                Round(-.295f+i*.201f,.554f,-.099f,.13f,.252f,"FF8836",.014f,4);
                Ball(-.296f+i*.114f,.254f,-.402f,.06f,.019f,.025f,ink);
                Ball(-.315f+i*.167f,.094f,-.335f,.125f,.082f,.118f,cream);
                Ball(-.296f+i*.046f,.187f,-.406f,.07f,.058f,.046f,cream);
            }
            Ball(-.296f,.212f,-.449f,.036f,.021f,.015f,"A04339");
            for(int i=0;i<15;i++) {
                float a=.124f*i;
                Ball(.248f+.445f*Cos(a),.109f,-.407f*Sin(a),.104f,.098f,.097f,i>11?cream:"FF8F31",10);
            }
        });
    }
    void Plant(float x,float y,float z,float s,string pot) {
        Local(V(x,y,z),Vector3.zero,()=>{
            Round(0,.244f*s,0,.251f*s,.488f*s,pot,.325f*s);
            Ring(0,.45f*s,0,.312f*s,.037f*s,pot,24);
            Round(0,.49f*s,0,.28f*s,.015f*s,"613F41");
            for(int i=0;i<10;i++)Local(Vector3.zero,V(0,i*137.5f,0),()=>{
                float h=(1.15f-.063f*i)*s,w=(.044f+i*.032f)*s;
                Rod(V(0,.47f*s,0),V(w,h,0),.013f*s,teal);
                Local(V(w,h,0),V(0,0,-12-i*6.9f),()=>
                     Ball(0,0,0,.067f*s,.324f*s,.138f*s,new[]{"158B75","41BA84","91D753","228D70"}[i%4],12));
            });
        });
    }
}
