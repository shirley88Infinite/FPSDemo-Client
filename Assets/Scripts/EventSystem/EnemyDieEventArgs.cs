using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDieEventArgs
{
    public int RemainNum;
    public int TotalNum;
    public int KillNum;

    public EnemyDieEventArgs(int remain, int total, int kill)
    {
        RemainNum = remain;
        TotalNum = total;
        KillNum = kill;
    }
}
