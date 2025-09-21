using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soft98Asp.Data;
using soft98Asp.DTO;
using soft98Asp.Model;

namespace soft98Asp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SofPostsController : ControllerBase
    {
        private readonly SoftDbContext dbContext;

        public SofPostsController(SoftDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllposts()
        {
            var Posts = dbContext.Posts.ToList();
            return Ok(Posts);
        }

        [HttpPost]
        public IActionResult AddPosts(PostDto req)
        {
            var domainModelPosts = new Post
            {
                Id = Guid.NewGuid(),
                headText = req.headText,
                title = req.title,
                feature1 = req.feature1,
                feature2 = req.feature2,
                feature3 = req.feature3,
                feature4 = req.feature4,
                feature5 = req.feature5,
                imageUrl = req.imageUrl,
            };
            dbContext.Posts.Add(domainModelPosts);
            dbContext.SaveChanges();

            return Ok(domainModelPosts);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeletePosts(Guid id)
        {
            var post = dbContext.Posts.Find(id);
            if (post != null)
            {
                dbContext.Posts.Remove(post);
                dbContext.SaveChanges();
            }
            return Ok();
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetPost(Guid id) {
            var post = dbContext.Posts.Find(id);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public ActionResult UpdatePost(Guid id, [FromBody] PostDto req)
        {
            var post = dbContext.Posts.Find(id);
            if (post == null)
            {
                return NotFound("پست یافت نشد");
            }

            post.title = req.title;
            post.headText = req.headText;
            post.feature1 = req.feature1;
            post.feature2 = req.feature2;
            post.feature3 = req.feature3;
            post.feature4 = req.feature4;
            post.feature5 = req.feature5;
            post.imageUrl = req.imageUrl;
            dbContext.SaveChanges();

            return Ok(post);
        }
    }

}
