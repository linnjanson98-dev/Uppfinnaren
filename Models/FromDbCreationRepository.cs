using System;
using Uppfinnaren.Controllers;

namespace Uppfinnaren.Models;
//Gjorde om min MockCreationsRepository till FromDbCreationsRepository, kallar den för FromDb för att jag här plockar all data från min AppDbContext
//Hade kanske kunnat kalla den för CreationRepository, men tänkte att detta fortfarande är lite under development data. 
public class FromDbCreationsRepository : ICreationRepository
{

    private readonly AppDbContext _context;

    public FromDbCreationsRepository(AppDbContext context)
    {
        _context = context;
    }

   
    public IEnumerable<CreationCategory> AllCreationCategories => _context.CreationCategories;
    public CreationCategory? GetCreationCategoryByID(int creationCategoryID) => AllCreationCategories.FirstOrDefault(c => c.CreationCategoryID == creationCategoryID);
    public IEnumerable<Creation> AllCreations => _context.Creations;
    public Creation? GetCreationByID(int creationID) => AllCreations.FirstOrDefault(c => c.CreationID == creationID);
    public IEnumerable<Creation> GetAllCreationsByCategoryID(int id)
    {
        return _context.Creations.Where(c => c.CreationCategoryID == id);
    }

}
