using Masrwof.Data;
using Masrwof.Interfaces;
using Masrwof.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Masrwof.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }
        public void InitializeDatabase()
        {
            _context.Database.EnsureCreated();
        }

        public List<Category> GetAllCategory()
        {
            return _context.Categories.ToList();
        }

        public Category GetCategoryById(Guid id)
        {
            return _context.Categories.FirstOrDefault(e => e.Id == id);
        }

        public void UpdateCategory(Guid id,Category category)
        {
            if (category == null) return;
            category.Id = id;
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public void AddCategory(Category category)
        {
            if (category == null) return;

            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void DeleteCategory(Guid id)
        {
            var expense = _context.Categories.FirstOrDefault(e => e.Id == id);
            if (expense != null)
            {
                _context.Categories.Remove(expense);
                _context.SaveChanges();
            }
        }

        public decimal GetTotalCategory()
        {

            return _context.Categories.Count();
        }
    }
}