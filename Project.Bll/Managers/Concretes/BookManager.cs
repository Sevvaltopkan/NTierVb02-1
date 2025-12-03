using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using NTierVb02._1.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class BookManager(IBookRepository repository, IMapper mapper) : BaseManager<BookDto, Book>(repository, mapper), IBookManager
    {
    }
}

