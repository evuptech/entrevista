using Projeto.Core.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projeto.Core.Infrastructure.Database
{
    /// <summary>
    /// Interface para operações CRUD básicas
    /// ou seja, Create, Read, Update e Delete
    /// Implementa o padrão de repositório genérico
    /// </summary>
    public interface ICrudService<T> 
        where T: IEntity
    {
        public T GetById(int id);
        public void Insert(T entity);
        public void Update(T entity);
        public void Delete(T entity);
        public List<T> GetAll();
    }
}
