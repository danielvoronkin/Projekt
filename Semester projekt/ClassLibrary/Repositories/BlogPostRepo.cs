using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public class BlogPostRepo : IBlogPostRepo
    {
        private List<BlogPost> Posts = new List<BlogPost>();

        public void Add(BlogPost post)
        {
            Posts.Add(post);
        }

        public void Delete(int id)
        {
            BlogPost post = GetById(id);
            if (post != null)
            {
                Posts.Remove(post);
            }
        }

        public List<BlogPost> GetAll()
        {
            return Posts.ToList();
        }

        public BlogPost GetById(int id)
        {
            foreach (BlogPost post in Posts)
            {
                if (post.Id == id)
                {
                    return post;
                }
            }
            return null;
        }

        public void Update(BlogPost post)
        {
            for (int i = 0; i < Posts.Count; i++)
            {
                if (Posts[i].Id == post.Id)
                {
                    Posts[i] = post;
                }
            }
        }
    }
}
