using System.Diagnostics;
using DtosProject.Models;
using DtosProject.DTOs;
using DtosProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace DtosProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ClientService _clientService;
        public HomeController(ClientService clientService)
        {
            _clientService = clientService;
        }
        [HttpGet]
        public IActionResult Index(string? search)
        {
            var clients = _clientService.GetAll();
            if (!string.IsNullOrEmpty(search))
            {
                clients = clients
                    .Where(c => c.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Search = search;
            return View(clients);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var client = _clientService.GetDetails(id);
            if (client == null)
            {
                return NotFound();
            }
            return View(client);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ClientFormModel());
        }
        [HttpPost]
        public IActionResult Create(ClientFormModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = new CreateClientDto
                {
                    FullName = model.FullName,
                    Email = model.Email
                };

                _clientService.AddClient(dto);
                return RedirectToAction("Index");
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var client = _clientService.GetDetails(id);
            if (client == null) return NotFound();
            var model = new ClientFormModel
            {
                FullName = client.FullName,
                Email = client.Email
            };

            ViewBag.ClientId = id;
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(int id, ClientFormModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = new UpdateClientDto
                {
                    Id = id,
                    FullName = model.FullName,
                    Email = model.Email
                };

                _clientService.Update(dto);
                return RedirectToAction("Index");
            }

            ViewBag.ClientId = id;
            return View(model);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _clientService.Delete(id);
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}