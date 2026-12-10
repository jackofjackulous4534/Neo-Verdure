using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Object = System.Object;
using UnityEditor;

public static class ServiceLocator
{
    private static HashSet<Object> _services = new HashSet<Object>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void ClearServiceList()
    {
        _services = new HashSet<Object>();
    }

    public static void AddService(Object service)
    {
        _services.Add(service);
    }
    public static void RemoveService(Object service)
    {
        _services.Remove(service);
    }

    /// <summary>
    /// Looks for the first service of type T, returns true if found and outs the service, else returns false.
    /// </summary>
    /// <typeparam name="T">Type of service to search for.</typeparam>
    /// <param name="obj">First service of type T.</param>
    /// <returns>True if a service was successfully found, else false.</returns>
    public static bool GetService<T>(out T obj)
    {
        _services.Remove(null);
        obj = (T)_services.FirstOrDefault(x => x is T);
        if (EqualityComparer<T>.Default.Equals(obj, default))
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    /// <summary>
    /// Returns a list of all services of type T. Returns an empty list if none are found.
    /// </summary>
    /// <typeparam name="T">Type of service to search for.</typeparam>
    /// <returns>All services of type T. Returns an empty list if none are found.</returns>
    public static List<T> GetAllServices<T>()
    {
        _services.Remove(null);
        List<T> objs = new List<T>();
        foreach (var obj in _services.ToArray())
        {
            if (obj is T) 
            {
                objs.Add((T)obj);
            }
        }
        return objs;
    }
}
