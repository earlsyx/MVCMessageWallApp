using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCMessageWall.Models;

namespace MVCMessageWall.Controllers
{
    // class - HomeController: Inherits from Controller.
   
    public class HomeController : Controller
    {
         
        private readonly ILogger<HomeController> _logger;

        //Construcotr:, we gather the logger for this, getting the logger instance from dependency injection
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //Controller has actions, each actions corresponds to a view
        // route for mvc controller/action/id, ControllerName /Home /Index 

        //MVC Came out first, speration of concern web applicaiton type.
        // big setp from webforms, stateful etc.
        // put post delete inside a controller beside get. 
        //it can get complex.
        //still benefit to mvc. starts with razor pages. pactiaclly thesame or the same.
        //excel at, supporting SPA-single page application,
        // a single page application typically is one where the front end or parts of the front end are written in javascript, because js runs in client side, meaningyou don't have to do full page refresh everytime you refresh
        //data. they can store data between calls and yet not be stateful in server side.
        // angular , veu, react. mix with .net mvc.

        //the idea with application programming interface  , is that it is a user interface, it's just that the user is not nesessarily a person.  An API is designed to talk with another application, and so they are excellent for middle tier type of applicaiton , ex. you have a mobile app, that mobile app had to get data form your data base, you probably don't want to put direct source records to your database, might not even be able to, where as you can have it talk to an api, is web app that you can send into and get data from , just send and receive data, no visual, tho you can, but just a list of data.

        // scaffold - automated way to quickly generate the basic code and files for a module, model, controller, or view

        // ValidateAntiForgeryToken -- when you have that form tag on your html form, it put's in a hidden field for validating that this is a validd form , so when you post the data they basically post that hidden value back to your server. Make sure the person who is calling the post for create actually loaded up that page and post it through the page we actualyl created, otherwise somebeody else can create a form like yours and post to your controller and pottentialy give oyu bad data// protection measure, specify it. razor pages impleted by default. passing id. acutal data. id form, delet, viewing deeting xaple. wire up index page.

        // MVC is stateless meaning:it;s not gonna remember my information when i post the value and the time when i read it again, not remembering teh value between call somehow.
        // dll, really if i want valdiaiton i just creat my own models because the view has specific infromation you can add to a model.

        // model for user interfac spcific stuff, that's why we havw model look smilar differnet levle n app, iecourage

        // authentication, here is who i am

        // the concept with ORM, we don't really think about the database we just ask for information that is given to us.
        // excellent until it breaks and is exsellent.

        //sqlite, self contained dll style database so you candeploy anytinh in a web servee

        //partial view tag, a pkikece of code that allows you sto use thinsgo ver and over again
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
