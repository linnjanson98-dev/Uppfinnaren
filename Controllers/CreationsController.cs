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
		return View(_creationRepository.AllCreations);
	}

	

}
