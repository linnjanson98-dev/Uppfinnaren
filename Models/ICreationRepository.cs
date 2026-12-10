using System;
using Uppfinnaren.Models;

    public interface ICreationsRepository
{
	
	IEnumerable<Creation> AllCreations { get; } //Lista med alla creations
	Creation? GetCreationByID(int creationID); //För att få tag på en specifik Creation

}
