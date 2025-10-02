using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleData 
{
   internal int killNum;
   internal int assistNum;
   internal int damageNum; 

   internal void AddKillNum()
   {
    killNum++;
   }
   internal void AddAssistNum()
   {
    assistNum++;
   }
   internal void AddDamageValue(int damage)
   {
    damageNum += damage;
   }
   
}
