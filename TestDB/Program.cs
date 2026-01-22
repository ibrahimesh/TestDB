namespace TestDB
{
    public class Program
    {
        static void Main(string[] args)
        {
            var context = new DBcontexDemo();
            var CategoryA = new Category { Name = "Category A" };
            AddCategory(context, CategoryA.Name);
            var CategoryB = new Category { Name = "Category B" };
            var id  =AddCategory(context, CategoryB.Name);
            AddProduct(context, "Product 1", 10.99m, id);
            AddProduct(context, "Product 2", 15.49m, id);
            AddProduct(context, "Product 3", 7.99m, id);

        }


        static int AddCategory(DBcontexDemo context, string name)
        {
            var category = new Category { Name = name };
            var entityEntry = context.Categories.Add(category);
            context.SaveChanges();

            return entityEntry.Entity.Id;
        }

        static void AddProduct(DBcontexDemo context, string name, decimal price, int categoryId)
        {
            var product = new Product { Name = name, Price = price, CategoryId = categoryId };
            context.Products.Add(product);
            context.SaveChanges();
        }

    }
}