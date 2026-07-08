using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneArcade.DAL.Models; 
namespace ZoneArcade.DAL
{
    public class CategoryDAL : ICategoryDAL
    {
        private readonly SHOPContext db;

        public CategoryDAL()
        {
            this.db = new SHOPContext();
        }

        public void addCategory(Categories categories)
        {
            db.Categories.Add(categories);
            db.SaveChanges();
        }

        public void DeleteCategory(int categoryId)
        {
            var category = db.Categories.FirstOrDefault(x => x.CategoryId == categoryId);
            if (category != null)
            {
                db.Categories.Remove(category);
                db.SaveChanges();
            }
        }

        public List<Categories> GetAllCategories()
        {
            return db.Categories.Include(c => c.Products)
             .ToList();
        }

        public Categories GetCategoryById(int categoryid)
        {
            return db.Categories
                     .Include(c => c.Products)
                     .FirstOrDefault(x => x.CategoryId == categoryid);
        }

        public void UpdateCategory(Categories categories)
        {
            var category = db.Categories.FirstOrDefault(x => x.CategoryId == categories.CategoryId);

            if (category != null)
            {
                category.CategoryName = categories.CategoryName;
                db.SaveChanges();
            }
        }
    }
}