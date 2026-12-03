using UnityEngine;

public class Item 
{
    public string name;
    public int id;

    public virtual void Use()
    {
        Debug.Log(name + "»ç¿ë");

    }
}
