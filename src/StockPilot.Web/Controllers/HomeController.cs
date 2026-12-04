using Microsoft.AspNetCore.Mvc;
namespace StockPilot.Web.Controllers;
public class HomeController:Controller{public IActionResult Index()=>Content("StockPilot inventory demo. Visit the README for setup and planned features.");}