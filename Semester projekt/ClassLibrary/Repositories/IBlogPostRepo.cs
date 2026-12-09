using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Repositories
{
    public interface IBlogPostRepo
    {
        void Add(BlogPost post);
        BlogPost GetById(int id);
        List<BlogPost> GetAll();
        void Update(BlogPost post);
        void Delete(int id);
    }
}
