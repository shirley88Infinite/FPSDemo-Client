using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AccountDataExtension
{
    public static void SetPassword(this AccountData data, string password)
    {
        data.Password = password;
    }

    public static void SetName(this AccountData data, string name)
    {
        data.Name = name;
    }

    public static void SetID(this AccountData data, int id)
    {
        data.Id = id;   
    }
}
