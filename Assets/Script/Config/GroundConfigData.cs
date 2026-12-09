using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GroundConfigData 
{
    public static GroundConfig GetFloorConfig(int ID)
    {
        return groundConfigs.Find((x) => { return x.Ground_ID == ID; });
    }
    public readonly static List<GroundConfig> groundConfigs = new List<GroundConfig>()
    {
        /*荒地*/new GroundConfig(){ Ground_ID = 1000,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(118,94,66,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*草地*/new GroundConfig(){ Ground_ID = 1001,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(27,88,33,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*浅草*/new GroundConfig(){ Ground_ID = 1002,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(27,88,33,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*苔原*/new GroundConfig(){ Ground_ID = 1003,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(94,121,134,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*雪原*/new GroundConfig(){ Ground_ID = 1004,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(155,160,160,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*沙漠*/new GroundConfig(){ Ground_ID = 1005,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(175,147,92,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*沼泽*/new GroundConfig(){ Ground_ID = 1006,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(175,147,92,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*冰面*/new GroundConfig(){ Ground_ID = 1007,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(175,147,92,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*火山*/new GroundConfig(){ Ground_ID = 1008,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(175,147,92,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*疫病*/new GroundConfig(){ Ground_ID = 1009,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(175,147,92,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*木制地板*/new GroundConfig(){ Ground_ID = 2000,Ground_Age = AgeGroup.UnNature,Ground_Color = new Color32(129,91,53,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*石砖地板*/new GroundConfig(){ Ground_ID = 2001,Ground_Age = AgeGroup.UnNature,Ground_Color = new Color32(93,102,116,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*人造耕地*/new GroundConfig(){ Ground_ID = 2002,Ground_Age = AgeGroup.UnNature,Ground_Color = new Color32(57,37,31,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*金属地砖*/new GroundConfig(){ Ground_ID = 2003,Ground_Age = AgeGroup.UnNature,Ground_Color = new Color32(57,37,31,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*酸砖地砖*/new GroundConfig(){ Ground_ID = 2004,Ground_Age = AgeGroup.UnNature,Ground_Color = new Color32(57,37,31,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*蓝色地毯*/new GroundConfig(){ Ground_ID = 3001,Ground_Age = AgeGroup.UnNature,Ground_Color = new Color32(57,37,31,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_草原*/new GroundConfig(){ Ground_ID = 9000,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_冰川*/new GroundConfig(){ Ground_ID = 9001,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_岩浆*/new GroundConfig(){ Ground_ID = 9002,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_沙漠*/new GroundConfig(){ Ground_ID = 9003,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_硫磺*/new GroundConfig(){ Ground_ID = 9004,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_海洋*/new GroundConfig(){ Ground_ID = 9005,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
        /*水_冥河*/new GroundConfig(){ Ground_ID = 9006,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(24,50,80,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },

        /*坑*/new GroundConfig(){ Ground_ID = 9999,Ground_Age = AgeGroup.Nature,Ground_Color = new Color32(23,12,11,255),
            Ground_Raw=new List<ItemRaw>(){ new ItemRaw(1001,2) } },
    };

}
[Serializable]
public struct GroundConfig
{
    public short Ground_ID;
    public AgeGroup Ground_Age;
    public Color32 Ground_Color;
    public List<ItemRaw> Ground_Raw;
}
