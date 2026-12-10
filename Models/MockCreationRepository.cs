using System;

namespace Uppfinnaren.Models;

public class MockCreationsRepository : ICreationsRepository
{
	
	public IEnumerable<Creation> AllCreations => new List<Creation>
	{
		new Creation { Title = "Fågelholk", Material = "Ek", Description = "Busig fågelholk med färgglada dekorationer.", CreationID = 1 },
        new Creation { Title = "Skärbräda", Material = "Kastanje", Description = "En nytolkning av den klassiska träskärbrädan.", CreationID = 2 }

    };
	
	public Creation? GetCreationByID(int creationID) => AllCreations.FirstOrDefault(c => c.CreationID == creationID);

}
