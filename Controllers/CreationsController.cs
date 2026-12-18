using Microsoft.AspNetCore.Mvc;
using System;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class CreationsController : Controller
{
	private readonly ICreationRepository _creationRepository;

	public CreationsController(ICreationRepository creationRepository)
	{ 
        _creationRepository = creationRepository;
    }

	public IActionResult Index()
	{
		return View(_creationRepository.AllCreationCategories); //Här kanske det behövs nåt annat? Typ min CreationsList 
	}

	public IActionResult Category(int id)
	{
		ViewBag.Category = _creationRepository.GetCreationCategoryByID(id);
		return View(_creationRepository.GetAllCreationsByCategoryID(id));
	}
	
}
