using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class RandomManager
{
    public static int Range(int value, int min, int max, int salt = 0)
    {
        if (max <= min) return min;   // 或 throw，见下方讨论
        uint range = (uint)(max - min);

        uint x = (uint)value;
        x ^= (uint)salt * 0x9E3779B9u;
        x ^= x >> 16;
        x *= 0x7feb352du;
        x ^= x >> 15;
        x *= 0x846ca68bu;
        x ^= x >> 16;

        return min + (int)(x % range);
    }
    public static int Range(short value, int min, int max, int salt = 0)
    {
        if (max <= min) return min;   // 或 throw，见下方讨论
        uint range = (uint)(max - min);

        uint x = (ushort)value;
        x ^= (uint)salt * 0x9E3779B9u;
        x ^= x >> 16;
        x *= 0x7feb352du;
        x ^= x >> 15;
        x *= 0x846ca68bu;
        x ^= x >> 16;

        return min + (int)(x % range);
    }
}
