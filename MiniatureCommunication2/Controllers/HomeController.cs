using Microsoft.AspNetCore.Mvc;

namespace MiniatureCommunication2.Controllers {
	public class HomeController : Controller {
		public HomeController() {

		}

		[HttpGet("")]
		[HttpGet("Index")]
		public IActionResult HomeIndex() => View();
	}
}
