using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    // User story 13: et blogopslag om sejlklubben
    public class BlogPost
    {
        private static int _nextId = 1;
        public int Id { get; private set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public Member Author { get; set; }
        public DateTime Created { get; private set; }

        public BlogPost(string title, string text, Member author)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Opslaget skal have en titel.");
            }
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException("Opslaget skal have en tekst.");
            }

            Id = _nextId++;
            Title = title;
            Text = text;
            Author = author;
            Created = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Id}: {Title} ({Created:dd-MM-yyyy}) af {Author.Name}: {Text}";
        }
    }
}
