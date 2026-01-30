using Ef_Intro.Context;
using Ef_Intro.Entities;

EShopDbContext context = new EShopDbContext();
//Category category1 = new Category() { Name = "Computer" };
//Category category2 = new Category() { Name = "Phone" };
//Category category3 = new Category() { Name = "Tablet" };

//List<Category> categories = new List<Category>() { category1, category2, category3 };
//Add etmek ucun 2 yol var
//1-ci yol Add metodu ile - context.Categories.Add(category1);
//2-ci yol AddRange metodu ile - context.Categories.AddRange(category1, category2, category3);
//context.Categories.AddRange(categories);
//context.Categories.AddRange(category1, category2, category3);
//context.SaveChanges();





//Product product1 = new Product() { Name = "Lenovo", Price = 1500, CategoryId = 1 };
//Product product2 = new Product() { Name = "HP", Price = 1700, CategoryId = 1 };
//Product product3 = new Product() { Name = "Asus", Price = 1300, CategoryId = 1 };
//Product product4 = new Product() { Name = "Iphone", Price = 2000, CategoryId = 2 };
//Product product5 = new Product() { Name = "Samsung", Price = 1800, CategoryId = 2 };
//Product product6 = new Product() { Name = "Xiaomi", Price = 1600, CategoryId = 2 };

//List<Product> products = new List<Product>() { product1, product2, product3, product4, product5, product6 };

//context.Products.AddRange(products);
//context.SaveChanges(); - Yalniz database deyisiklikler oldugu zaman lazim olur INSERT , UPDATE, DELETE (add ,remove,update)

//var categories = context.Categories.ToList();
//foreach (var category in categories)
//{
//    Console.WriteLine($"Id: {category.Id} Name: {category.Name}");
//}

//var category = context.Categories.Find(2);
//Console.WriteLine(category.Id +" " + category.Name);

//var category = context.Categories.FirstOrDefault(c => c.Id == 3);
//Console.WriteLine(category.Id + " " + category.Name);

//var category = context.Categories.FirstOrDefault(c => c.Id == 3);
//if (category != null)
//{
//    category.Name = "Yeni Tablet";
//    context.SaveChanges();
//}


//var category = context.Categories.FirstOrDefault(c => c.Id == 3);
//if (category != null)
//{
//    context.Categories.Remove(category);
//    context.SaveChanges();
//}



//var products = context.Products.ToList();

//foreach (var product in products)
//{
//    Console.WriteLine($"Id: {product.Id} Name: {product.Name} Price: {product.Price} CategoryId: {product.CategoryId}");
//}




