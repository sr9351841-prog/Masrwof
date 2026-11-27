using System;
using System.Collections.Generic;
using System.Text;
using Masrwof.Models;
using System.Collections.Generic;

namespace Masrwof.Interfaces
{
    public interface ICategoryService
    {
        void AddCategory(Category category);
        List<Category> GetAllCategory();
        Category GetCategoryById(Guid id); 
        void DeleteCategory(Guid id); 
        void UpdateCategory(Guid id ,Category category);
        decimal GetTotalCategory();
    }
}
