using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Domain.Entities;

namespace UdemyCarBook.Application.Interfaces.BlogInterfaces
{
    public interface IBlogRepository
    {
        public List<Blog> GetLast3BlogsWithAuthors();//Son 3 blogu yazarları ile birlikte getir
        public List<Blog> GetAllBlogsWithAuthors();//Tüm blogları yazarları ile birlikte getir
        public List<Blog> GetBlogByAuthorId(int id);//Blogları yazar id sine göre getir
    }
}
