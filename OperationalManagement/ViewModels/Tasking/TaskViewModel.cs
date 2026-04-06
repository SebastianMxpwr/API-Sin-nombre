using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationalManagement.ViewModels.Tasking
{
    public class TaskViewModel
    {
        public string TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public int Priority { get; set; }
    }

    public class CreateTaskViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
    }

    public class UpdateTaskViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }

    }



    public class CategoryViewModel
    {
        public string CategoryId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Color { get; set; }
    }

    public class CreateCategoryViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
    }
     public class UpdateCategoryViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
    }
}
