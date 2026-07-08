using ZoneArcade.DAL;        
using ZoneArcade.DAL.Models; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneArcade.BLL
{
    public class CategoryBLL : ICategoryBLL
    {
        private readonly ICategoryDAL categoryDAL;

        public CategoryBLL()
        {
            this.categoryDAL = new CategoryDAL();
        }

        public void addCategory(Categories categories)
        {
            categoryDAL.addCategory(categories);
        }

        public void DeleteCategory(int categoryid)
        {
            categoryDAL.DeleteCategory(categoryid);
        }

        public List<Categories> GetAllCategories()
        {
            return categoryDAL.GetAllCategories();
        }

        public Categories GetCategoryById(int id)
        {
            return categoryDAL.GetCategoryById(id);
        }

        public void UpdateCategory(Categories categories)
        {
            categoryDAL.UpdateCategory(categories);
        }
    }
}