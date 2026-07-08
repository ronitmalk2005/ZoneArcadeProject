using ZoneArcade.DAL.Models; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneArcade.DAL
{
    public interface ICategoryDAL
    {
        List<Categories> GetAllCategories();

        Categories GetCategoryById(int id);

        void addCategory(Categories categories);

        void DeleteCategory(int categoryid);

        void UpdateCategory(Categories categories);
    }
}