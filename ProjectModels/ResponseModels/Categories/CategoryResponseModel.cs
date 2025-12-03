using NTierVb02._1.Entities.Enums;


namespace Project.Models.ResponseModels.Categories
{
    public class CategoryResponseModel
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public DataStatus Status { get; set; }
    }
}

