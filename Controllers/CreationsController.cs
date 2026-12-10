using Microsoft.AspNetCore.Mvc;
using System;

namespace Uppfinnaren.Controllers;

public class CreationsController : Controller
{
	private readonly ICreationsRepository _creationRepository;

	public CreationsController(ICreationsRepository creationRepository)
    {

        _creationRepository = creationRepository;

    }

	public IActionResult Index()
	{
		ViewBag.message = "Welcome to the Creations page!";
		return View(_creationRepository.AllCreations);
	}

	

}
