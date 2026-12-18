using System;

namespace Uppfinnaren.Models;

public class Creation
{
	
	//Nu får varje objekt en bild när de skapas och ett CategoryID för att sorteras rätt. 

	public string Title { get; set; } = string.Empty;
	public string Material { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
	public string ImageUrl { get; set; } = string.Empty; 
	
    public int CreationID { get; set; } //Detta är inte mest nödvändigt nu, men om jag skulle byggt ut med mer detaljerade sidor för varje alster är denna bra 
	public int CreationCategoryID { get; set; }

}
