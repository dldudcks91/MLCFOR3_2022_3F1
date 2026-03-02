using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PoolBase<T> where T : class
{
    //  Instance count to create
    //  short count;

    public delegate T Func();
    Func create_fn;

    //  Instances
    //  public Stack<T> objects;
    public Dictionary<string, Stack<T>> objects_map = new Dictionary<string, Stack<T>>();
    public Dictionary<string, short> objects_map_count = new Dictionary<string, short>();

    public void CreateObjectPool(short count, string name, Func fn)
    {
        this.create_fn = fn;

        Stack<T> temp_objects = new Stack<T>(count);
        this.objects_map.Add(name, temp_objects);
        this.objects_map_count.Add(name, count);
        allocate(name);
    }

    void allocate(string name)
    {
        for(int i = 0; i < this.objects_map_count[name]; i++)
        {
            this.objects_map[name].Push(this.create_fn());
        }
    }

    public T pop(string name)
    {
        if(this.objects_map[name].Count <= 0)
        {
            allocate(name);
        }

        return this.objects_map[name].Pop();
    }

    public void push(T obj, string name)
    {
        this.objects_map[name].Push(obj);
    }
}
