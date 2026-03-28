using FrontEndCoreV2.Middleware.Messaging;
using FrontEndCoreV2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;

namespace FrontEndCoreV2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TestMessaging _singletonMessaging;
        private readonly SendNewPost _sendNewPost;

        public HomeController(ILogger<HomeController> logger, TestMessaging testMessaging, SendNewPost sendNewPost)
        {
            _logger = logger;
            _singletonMessaging = testMessaging;
            _sendNewPost = sendNewPost;
        }

        public async Task<IActionResult> Index()
        {
            //var data = _singletonMessaging.TestSender();
            //await Task.WhenAll(data);
            //PostModel post = new PostModel();
            //post.Title = "Test Title";
            //post.Content = data;
            //return View(post);

            //var data = await _singletonMessaging.TestSender(); // Assuming TestSender returns a collection
            //var posts = data.Select(item => new PostModel
            //{
            //    Title = "Test Title", // You might want to set actual title/content based on 'item'
            //    Content = item.ToString() // Assuming 'item' represents the content of the post
            //});

            //return View(posts);

            //List<postDTO> data = await _singletonMessaging.TestSender(); // Assuming TestSender returns a single piece of data
            List<postDTO> data = new List<postDTO>();

            data.Add(new postDTO { user = "Test Title", post_text = "Test Content" });


            return View(data);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Submit(NewPost model)
        {
            // Your specific function logic here
            var inputText = model.PostContent;
            // Do something with inputText...
            //List<postDTO> data = await _sendNewPost.TestSender(inputText);
            List<postDTO> data = new List<postDTO>();

            data.Add(new postDTO { user = "Test Title", post_text = "Test Content" });
            // For demonstration, we'll just return the input text to the view
            ViewBag.Message = $"You entered: {inputText}";
            return View("Index", data);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
