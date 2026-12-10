using System;

namespace Uppfinnaren.Models;

public class Creation
{
	
	//Vad behöver man för delar av ett alster?
	//Info?
	//Bild?
	//Titel?
	//ID? 

	public string Title { get; set; } = string.Empty;
	public string Material { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
	//public string ImageUrl { get; set; } = string.Empty; 
	//URL till bild? Kanske räcker med att bara lägga in en bild i wwwroot-mappen och sedan länka så länge?
    public int CreationID { get; set; } //Unikt ID för varje alster? 

}
