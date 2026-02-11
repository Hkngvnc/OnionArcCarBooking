using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Application.Interfaces.BlogInterfaces;
using UdemyCarBook.Domain.Entities;
using UdemyCarBook.Persistence.Context;

namespace UdemyCarBook.Persistence.Repositories.BlogRepositories
{
    public class BlogRepository : IBlogRepository
    {
        private readonly CarBookContext _carBookcontext;

        public BlogRepository(CarBookContext context)
        {
            _carBookcontext = context;
        }

        public List<Blog> GetAllBlogsWithAuthors()
        {
            var values=_carBookcontext.Blogs.Include(x=>x.Author).ToList();
            return values;
        }

        public List<Blog> GetBlogByAuthorId(int id)
        {
            var values=_carBookcontext.Blogs.Include(x=>x.Author).Where(y=>y.BlogID==id).ToList();
            return values;
        }

        public List<Blog> GetLast3BlogsWithAuthors()
        {
            var values=_carBookcontext.Blogs.Include(x=>x.Author).OrderByDescending(x=>x.BlogID).OrderByDescending(x=>x.BlogID).Take(3).ToList();
            return values;
        }
    }
}
