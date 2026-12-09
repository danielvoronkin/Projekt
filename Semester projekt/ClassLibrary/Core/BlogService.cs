using System;
using System.Collections.Generic;
using System.Text;
using ClassLibrary.Models;
using ClassLibrary.Repositories;

namespace ClassLibrary.Core
{
    public class BlogService
    {
        private IBlogPostRepo _blogPostRepo;

        public BlogService(IBlogPostRepo blogPostRepo)
        {
            _blogPostRepo = blogPostRepo;
        }

        // User story 13: admin skriver et nyt blogopslag
        public BlogPost CreatePost(Member actingMember, string title, string text)
        {
            CheckAdmin(actingMember);
            BlogPost post = new BlogPost(title, text, actingMember);
            _blogPostRepo.Add(post);
            return post;
        }

        // User story 13: admin redigerer et gammelt opslag
        public void EditPost(Member actingMember, int postId, string newTitle, string newText)
        {
            CheckAdmin(actingMember);

            BlogPost post = _blogPostRepo.GetById(postId);
            if (post == null)
            {
                throw new ArgumentException($"Der findes intet opslag med id {postId}.");
            }
            if (string.IsNullOrWhiteSpace(newTitle) || string.IsNullOrWhiteSpace(newText))
            {
                throw new ArgumentException("Opslaget skal have både en titel og en tekst.");
            }

            post.Title = newTitle;
            post.Text = newText;
            _blogPostRepo.Update(post);
        }

        // Alle kan læse opslagene
        public List<BlogPost> GetAllPosts()
        {
            return _blogPostRepo.GetAll();
        }

        // Kun admin må skrive og redigere opslag
        private void CheckAdmin(Member actingMember)
        {
            if (actingMember == null || !actingMember.IsAdmin)
            {
                throw new ArgumentException("Kun admin må skrive og redigere blogopslag.");
            }
        }
    }
}
