

using classtask;

Category.CreatedPost("Test 1");
Category.CreatedPost("Test 2");
Category.CreatedPost("Test 3");
Category.CreatedPost("Test 4");

List<Category> categories = Category.GetCategories();

List<Category> filteredCategories = Category.GetCategoriesByName("3");

foreach (var category in filteredCategories)
{
    System.Console.WriteLine($"{category.Id}\t {category.Name} \t {category.CreatedAt:dd-MM-yyyy HH-mm ff}");
}