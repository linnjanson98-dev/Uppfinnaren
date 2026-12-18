namespace Uppfinnaren.Models
{
    public class CreationCategory
    {
        //Lagt till en Class för kategorier. 
        public int CreationCategoryID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CategoryImage { get; set; } = string.Empty;
    }
}
