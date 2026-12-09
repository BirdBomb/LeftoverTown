using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ActorConfigData 
{
    public static ActorConfig GetActorConfig(int ID)
    {
        return actorConfigs.Find((x) => { return x.ID == ID; });
    }
    public readonly static List<ActorConfig> actorConfigs = new List<ActorConfig>()
    {
        /*假人*/
        new ActorConfig(0),
        #region//市民
        /*村民*/
        new ActorConfig(id:100,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(0,1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(0,1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(9100,1,1), new LootFixedInfo(9101, 1, 1), new LootFixedInfo(9102, 1, 1), new LootFixedInfo(9103, 1, 1), new LootFixedInfo(9700,1,1) },
            lootRandomList:new LootRandomInfo[]{new LootRandomInfo(9901, 20,100,500)},
            lootRandomCount:1),
        /*矿石商人*/
        new ActorConfig(id:101,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            bagList:new LootFixedInfo[]{new LootFixedInfo(9100,1,1), new LootFixedInfo(9101, 1, 1), new LootFixedInfo(9102, 1, 1), new LootFixedInfo(9103, 1, 1), new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{ new LootRandomInfo(1011,5,5,800), new LootRandomInfo(1012,5,5,800),new LootRandomInfo(1013,5,5,800),new LootRandomInfo(1014,5,5,800) },
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*镇长*/
        new ActorConfig(id:102,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(0,1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5701, 1,1,500) },
            bagList:new LootFixedInfo[]{ new LootFixedInfo(4300,1,1),new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{ new LootRandomInfo(9912,1,1,1000) },
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*木材商人*/
        new ActorConfig(id:103,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(0,1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5708,1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(9100,1,1), new LootFixedInfo(9101, 1, 1), new LootFixedInfo(9102, 1, 1), new LootFixedInfo(9103, 1, 1), new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{ new LootRandomInfo(1000, 5,5,800), new LootRandomInfo(1001, 5,5,800),new LootRandomInfo(1100, 5,5,800) },
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*猎人*/
        new ActorConfig(id:104,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(5207,1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(0,1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(2201, 1,1) },
            goodList:new LootRandomInfo[]{ new LootRandomInfo(9000, 5,5,800), new LootRandomInfo(9001, 5,5,800),new LootRandomInfo(1022, 5,5,800) },
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*护卫*/
        new ActorConfig(id:105,hp:500,speed:10,status:StatusType.Human_Lawman,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(5002,1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5402,1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(2201,1,1) },
            lootFixed:new LootFixedInfo[]{new LootFixedInfo(9001,5,20)}
            ),

        /*农夫*/
        new ActorConfig(id:106,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(5200, 1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5700, 1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(9100,1,1), new LootFixedInfo(9101, 1, 1), new LootFixedInfo(9102, 1, 1), new LootFixedInfo(9103, 1, 1), new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{ new LootRandomInfo(6100,5,5,800),new LootRandomInfo(6101,5,5,800),new LootRandomInfo(6102,5,5,800) },
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*面包商人*/
        new ActorConfig(id:107,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(5206, 1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5707, 1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(9100,1,1), new LootFixedInfo(9101, 1, 1), new LootFixedInfo(9102, 1, 1), new LootFixedInfo(9103, 1, 1), new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{new LootRandomInfo(4106,1,1,800) },
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*啤酒商贩*/
         new ActorConfig(id:108,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(0, 1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5706, 1,1,500) },
            bagList:new LootFixedInfo[]{new LootFixedInfo(9100,1,1), new LootFixedInfo(9101, 1, 1), new LootFixedInfo(9102, 1, 1), new LootFixedInfo(9103, 1, 1), new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{new LootRandomInfo(4300,1,1,800)},
            goodCount:4,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),
        /*银行家*/
        new ActorConfig(id:109,hp:500,speed:10,status:StatusType.Human_Common,coin:200,
            hatList:new LootRandomInfo[]{new LootRandomInfo(0,1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5701, 1,1,500) },
            bagList:new LootFixedInfo[]{ new LootFixedInfo(4300,1,1),new LootFixedInfo(9700,1,1) },
            goodList:new LootRandomInfo[]{ new LootRandomInfo(9910,1,1,1000),new LootRandomInfo(9911,1,1, 1000) },
            goodCount:3,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100)}
            ),

        /*土匪*/
        new ActorConfig(id:110,hp:500,speed:10,status:StatusType.Human_Common,coin:1000,
            hatList:new LootRandomInfo[]{new LootRandomInfo(5202, 1,1,500) },
            clothesList:new LootRandomInfo[]{new LootRandomInfo(5402, 1,1,500) },
            bagList:new LootFixedInfo[]{ new LootFixedInfo(2304, 1,1) },
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(9901,20,100),new LootFixedInfo(9010, 5, 20) }
            ),
        #endregion
        #region//动物
        /*野兔*/
        new ActorConfig(id:200,hp:500,speed:30,status:StatusType.Animal_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(3101, 1,1) }),
        /*野鸡*/
        new ActorConfig(id:201,hp:500,speed:10,status:StatusType.Animal_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(3102, 1,1) }),
        /*野牛*/
        new ActorConfig(id:202,hp:2000,speed:10,status:StatusType.Animal_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(3100, 1,1) }),
        /*野马*/
        new ActorConfig(id:203,hp:2000,speed:50,status:StatusType.Animal_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(3100, 1,1) }),
        /*狼*/
        new ActorConfig(id:204,hp:2000,speed:20,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(3100, 1,1) }),
        #endregion
        #region//怪物
        /*野马*/
        new ActorConfig(id:300,hp:2000,speed:10,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(3100, 1,1) }),
        #endregion
        #region//僵尸
        /*普通僵尸*/
        new ActorConfig(id:400,hp:1000,speed:10,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{new LootFixedInfo(3104,1,1)}
            ),
        /*奔跑僵尸*/
        new ActorConfig(id:401,hp:1500,speed:30,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{new LootFixedInfo(3104,2,2)}
            ),
        /*喷射僵尸*/
        new ActorConfig(id:402,hp:1500,speed:10,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{new LootFixedInfo(3104,2,2)}
            ),
        /*木乃伊*/
        new ActorConfig(id:403,hp:1500,speed:10,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{new LootFixedInfo(3104,2,2)}
            ),
        /*焦尸*/
        new ActorConfig(id:404,hp:1500,speed:30,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{new LootFixedInfo(3104,2,2)}
            ),
        #endregion
        #region//机械
        /*投掷机器人*/
        new ActorConfig(id:500,hp:5000,speed:20,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(1113,2,4),new LootFixedInfo(1114,4,6),new LootFixedInfo(1200,1,4) }
            ),
        /*喷火机器人*/
        new ActorConfig(id:501,hp:5000,speed:20,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{ new LootFixedInfo(1113,2,4),new LootFixedInfo(1114,4,6),new LootFixedInfo(1200,1,4) }
            ),
        #endregion
        #region//载具
        /*木筏*/
        new ActorConfig(id:600,hp:1000,speed:20,armor:99,resistance:99,status:StatusType.Default,coin:0),
        /*小型自走车*/
        new ActorConfig(id:610,hp:1000,speed:40,armor:99,resistance:99,status:StatusType.Default,coin:0),
        /*大型自走车*/
        new ActorConfig(id:611,hp:1000,speed:50,armor:99,resistance:99,status:StatusType.Default,coin:0),
        #endregion
        #region//特殊人物
        /*背大包的商人*/
        new ActorConfig(id:700,hp:1000,speed:0,armor:99,resistance:99,status:StatusType.Human_Common,coin:200,
            goodList:new LootRandomInfo[]{ new LootRandomInfo(1000, 5,5, 800),new LootRandomInfo(1010,5,5, 800),new LootRandomInfo(6000,1,1, 1000) },
            goodCount:6
            ),
        #endregion
        #region//Boss
        /*铁钩僵尸*/
        new ActorConfig(id:900,hp:10000,speed:20,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{}
            ),
        /*米达斯之头*/
        new ActorConfig(id:901,hp:10000,speed:0,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{}
            ),
        /*米达斯之手*/
        new ActorConfig(id:902,hp:10000,speed:50,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{}
            ),
        /*米达斯之手*/
        new ActorConfig(id:903,hp:10000,speed:50,status:StatusType.Monster_Common,
            lootFixed:new LootFixedInfo[]{}
            ),
        #endregion
    };
}
public struct ActorConfig 
{
    public int ID;
    public string Name;
    public short Hp;
    public short Speed;
    public short Armor;
    public short Resistance;
    public StatusType Status;
    public int Coin;
    /// <summary>
    /// 帽子列表
    /// </summary>
    public LootRandomInfo[] Hat_List;
    /// <summary>
    /// 衣服列表
    /// </summary>
    public LootRandomInfo[] Clothes_List;
    /// <summary>
    /// 背包列表
    /// </summary>
    public LootFixedInfo[] Bag_List;
    /// <summary>
    /// 商品列表
    /// </summary>
    public LootRandomInfo[] Goods_List;
    /// <summary>
    /// 商品数量
    /// </summary>
    public int Goods_Count;
    /// <summary>
    /// 固定掉落物
    /// </summary>
    public LootFixedInfo[] LootFixed_List;
    /// <summary>
    /// 掉落物列表
    /// </summary>
    public LootRandomInfo[] LootRandom_List;
    /// <summary>
    /// 掉落物数量
    /// </summary>
    public int LootRandom_Count;

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="id">ID</param>
    /// <param name="hp">HP</param>
    /// <param name="speed"></param>
    /// <param name="armor"></param>
    /// <param name="resistance"></param>
    /// <param name="status"></param>
    /// <param name="coin"></param>
    /// <param name="hatList">帽子</param>
    /// <param name="clothesList">衣服</param>
    /// <param name="bagList"></param>
    /// <param name="goodList"></param>
    /// <param name="goodCount"></param>
    /// <param name="lootFixed"></param>
    /// <param name="lootRandomList"></param>
    /// <param name="lootRandomCount"></param>
    public ActorConfig(int id, string name = "", short hp = 1000, short speed = 0, short armor = 0, short resistance = 0, StatusType status = StatusType.Default, int coin = 0,
        LootRandomInfo[] hatList = null, LootRandomInfo[] clothesList = null, LootFixedInfo[] bagList = null,
        LootRandomInfo[] goodList = null, int goodCount = 0, LootFixedInfo[] lootFixed = null, LootRandomInfo[] lootRandomList = null, int lootRandomCount = 0)
    {
        ID = id;
        Name = name;
        Hp = hp;
        Speed = speed;
        Armor = armor;
        Resistance = resistance;
        Status = status;
        Coin = coin;
        Hat_List = hatList;
        Clothes_List = clothesList;
        Bag_List = bagList;
        Goods_List = goodList;
        Goods_Count = goodCount;
        LootFixed_List = lootFixed;
        LootRandom_List = lootRandomList;
        LootRandom_Count = lootRandomCount;
    }
}
