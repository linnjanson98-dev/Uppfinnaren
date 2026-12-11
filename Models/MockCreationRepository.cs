using System;

namespace Uppfinnaren.Models;

public class MockCreationsRepository : ICreationsRepository
{
	
	public IEnumerable<Creation> AllCreations => new List<Creation>
	{
		new Creation { Title = "Fågelholk", Material = "Ek", Description = "Busig fågelholk med färgglada dekorationer.", CreationID = 1 },
        new Creation { Title = "Fisk", Material = "Div. restmaterial", Description = "Roliga unika små fiska gjorda av restmaterial från andra projekt. Ingen fisk är den andra lik.", CreationID = 2 },
        new Creation { Title = "Hus", Material = "Div. restmaterial", Description = "Hus i olika färger och former. Gjorde i restmaterial från andra projekt. Vill du ha ett som ser ut som ditt egna hus så är det bara att beställa.", CreationID = 3 },
        new Creation { Title = "Gran", Material = "Kastanj", Description = "Trevlig liten gran gjord i kastanj med naturliga former och svepande mönster.", CreationID = 4 },
        new Creation { Title = "Kavlar", Material = "Björk", Description = "Kavlar med fina mönster. Gör bakningen ännu roligare, eller kanske lek med playdoh med barnen!", CreationID = 5 },
        new Creation { Title = "Bestick", Material = "Div. restmaterial", Description = "Roliga bestick gjorde från restmaterial. Välj roliga ansikten eller vanliga traditionella träbestick. ", CreationID = 6 }

    };
	
	public Creation? GetCreationByID(int creationID) => AllCreations.FirstOrDefault(c => c.CreationID == creationID);

}
