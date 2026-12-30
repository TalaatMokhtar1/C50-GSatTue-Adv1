using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment10
{
    internal interface IRepository<T>
    {
        void Add(T item);
        List<T> GetAll();
        T? GetById(int id);
        void Delete(int id);
    }
}
