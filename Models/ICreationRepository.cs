using System;
using Uppfinnaren.Models;

    public interface ICreationRepository
{
	//Jag utökade bara samma interface så den hanterade både kategorier och alla alster inom kategorierna.
	//Kunde nog ha gjort två stycken dock, men det tänkte jag inte på när jag arbetade och jag valde att lämna det såhär. 
	IEnumerable<CreationCategory> AllCreationCategories { get; } //Lista med alla kategorier
	CreationCategory? GetCreationCategoryByID(int creationCategoryID); //För att få tag på en specifik kategori

	//Här är samma fast för creations och inte kategorier. 
	IEnumerable<Creation> AllCreations { get; }
	Creation? GetCreationByID(int creationID);
	IEnumerable<Creation> GetAllCreationsByCategoryID(int id);

}
