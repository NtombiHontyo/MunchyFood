using FastFoodApp.Models;
using System.Linq;

namespace FastFoodApp.Services;

public static class OutletService
{
    static List<Outlet> Outlets { get; }
    static int nextId = 3;
    static OutletService()
    {
        Outlets = new List<Outlet>
        {
            new Outlet {Id = 1, Name = "McDonalds", IsHalaal = true},
            new Outlet {Id = 2, Name = "KFC", IsHalaal = false}, 
        };
    }
    public static List<Outlet> GetAll() => Outlets;

    public static Outlet? Get(int id) => Outlets.FirstOrDefault(o => o.Id == id);

    public static void Add(Outlet outlet)
    {
        outlet.Id = nextId++;
        Outlets.Add(outlet);
    }

    public static void Delete(int id)
    {
        var outlet = Get(id);
        if (outlet is null)
            return;
        
        Outlets.Remove(outlet);
        
    }

    public static void Update(Outlet outlet)
    {
        var index = Outlets.FindIndex(o => o.Id == outlet.Id);
        if(index == -1)
            return;

        Outlets[index] = outlet;
    }

}