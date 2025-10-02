using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ITableItem
{
    int Key();
}

public interface ITableManager
{
    string TableName();
    object TableData { get; }
}
public class SingletonTable<T>
{
    protected static readonly T ms_instance = Activator.CreateInstance<T>();
    public static T Instance { get { return ms_instance; } }

    protected SingletonTable() { }
}

public abstract class TableManager<T, U> : SingletonTable<U>, ITableManager where T : ITableItem
{
    // abstract functions need tobe implements.
    public abstract string TableName();
    public object TableData { get { return mItemArray; } }

    // the data arrays.
    T[] mItemArray;
    Dictionary<int, int> mKeyItemMap = new Dictionary<int, int>();

    internal TableManager()
    {
        Reset();
    }
    internal void Reset()
    {
        mItemArray = TableParser.Parse<T>(TableName());
        if (mItemArray == null) return;
        for (int i = 0; i < mItemArray.Length; i++)
            mKeyItemMap[mItemArray[i].Key()] = i;
    }
    public T GetItem(int key)
    {
        int itemIndex;
        if (mKeyItemMap.TryGetValue(key, out itemIndex))
            return mItemArray[itemIndex];
        return default(T);
    }
	public T[] GetAllItem()
	{
		return mItemArray;
	}
}