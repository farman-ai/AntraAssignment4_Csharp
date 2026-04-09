namespace AIISGNMENT04.Collections;

using System;
using System.Collections.Generic;

public class MyStack<T>
{
    private List<T> _items = new List<T>();
    
    public int  Count(){
        return _items.Count;
    }

    public void Push(T item)
    {
        _items.Add(item);
        
    }

    public T Pop()
    {
        int lastIndex = _items.Count - 1;
        if(lastIndex>0){
        T item = _items[lastIndex];
        _items.RemoveAt(lastIndex);
        return item; }
        else{
            Console.WriteLine("Stack is empty");
            return null;
        };
        }
    }
    
    
