//Prototype Design Pattern

/*
using System;
using System.Collections.Generic;
//product
// Id = "ksd"
// Name = "Product 1"
// Price  = 100
// Category = "Category 1"
// Description = "Description 1"
// ImageUrl = "http://localhost:5000/images/product1.jpg"



//Model
public class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public int Stock { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    public IList<string> Tags { get; set; }
}

class Program
{
    public static void Main()
    {
        Product product = new Product()
        {
            Id = "ksd",
            Name = "Product 1",
            Price  = 100,
            Category = "Category 1",
            Description = "Description 1",
            ImageUrl = "http://localhost:5000/images/product1.jpg",
            IsAvailable = true,
            Stock = 10,
            CreatedBy = "Admin",
            UpdatedBy = "Admin",
            Tags = new List<string>() { "Tag 1", "Tag 1", "Tag 1" }
        };

        // Creating a new Product object unnecessarily.
        Product copy = new Product();
        // Problem:
        // This does not create a new independent copy of the product.
        // It only copies the reference of the existing product object.
        // Now both 'product' and 'copy' point to the same object in memory.
        // So, changing any property through 'copy' will also affect 'product'.
        // The previously created new Product object becomes unused.
        copy = product;
        Console.WriteLine(copy.Name);
    }
}
*/


//Prototype Design Pattern

using System;
using System.Collections.Generic;

// Sample Product Data
// Id = "ksd"
// Name = "Product 1"
// Price  = 100
// Category = "Category 1"
// Description = "Description 1"
// ImageUrl = "http://localhost:5000/images/product1.jpg"


// Model
public class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public bool IsAvailable { get; set; }
    public int Stock { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    public IList<string> Tags { get; set; }

    // Clone method implements the Prototype Design Pattern.
    // It creates a new Product object by copying the existing object.
    public Product Clone()
    {
        // MemberwiseClone() creates a shallow copy of the current object.
        // All value-type properties are copied with their values.
        // Reference-type properties initially share the same references.
        Product copy = (Product) this.MemberwiseClone();

        // Creating a new List to avoid sharing the original Tags list.
        // This makes the Tags property independent in the copied object.
        // Without this line, changing a tag in the copied product
        // would also affect the original product.
        // This additional copying makes the Tags property a deep copy.
        copy.Tags = new List<string>(this.Tags);

        // Returning the newly cloned Product object.
        return copy;
    }
}

// Service

public interface IProductService
{
    // Creates copies of all products in the provided collection.
    IList<Product> CopyProducts(IList<Product> products);

    // Displays the details of a product.
    void ShowProduct(Product product);
    
}

public class ProductService : IProductService
{
    public IList<Product> CopyProducts(IList<Product> products)
    {
        // Creating a new list to store the cloned products.
        IList<Product> productsCopy = new List<Product>();
        
        // Iterating through each product in the original collection.
        foreach (Product product in products) {

            // Cloning the current product using the Prototype pattern.
            // A new independent Product object is created.
            Product productCopy = product.Clone();

            // Assigning a new unique ID to the cloned product.
            // Guid.NewGuid() generates a unique identifier.
            // The original product's ID remains unchanged.
            productCopy.Id = Guid.NewGuid().ToString();

            // Adding the cloned product to the new collection.
            productsCopy.Add(productCopy);
        }

        // Returning the collection containing all cloned products.
        return productsCopy;
    }

    public void ShowProduct(Product product) {

        // Displaying the basic information of the product.
        Console.WriteLine("Product Id: " + product.Id);
        Console.WriteLine("Product Name: " + product.Name);
        Console.WriteLine("Product Price: " + product.Price);
        Console.WriteLine("Product Category: " + product.Category);
        Console.WriteLine("Product Description: " + product.Description);

        // Iterating through the Tags collection and displaying each tag.
        foreach (string tag in product.Tags) {
            Console.WriteLine("Product Tag: " + tag);
        }
    }
}

class Program
{
    public static void Main()
    {
        // Creating the original collection of Product objects.
        IList<Product> products = new List<Product>() {
            new Product() { 
                Id = "ksd", 
                Name = "Product 1", 
                Price = 100, 
                Category = "Category 1", 
                Description = "Description 1", 
                ImageUrl = "http://localhost:5000/images/product1.jpg",
                Tags = new List<string>() {
                    "Tag 1",
                    "Tag 2",
                    "Tag 3"
                }
                },
            new Product() { 
                Id = "ksd", 
                Name = "Product 2", 
                Price = 200, 
                Category = "Category 2", 
                Description = "Description 2", 
                ImageUrl = "http://localhost:5000/images/product2.jpg",
                Tags = new List<string>() {
                    "Tag 1",
                    "Tag 2",
                    "Tag 3"
                }
                },
            new Product() { 
                Id = "ksd",
                Name = "Product 3", 
                Price = 300, 
                Category = "Category 3", 
                Description = "Description 3", 
                ImageUrl = "http://localhost:5000/images/product3.jpg",
                Tags = new List<string>() {
                    "Tag 1",
                    "Tag 2",
                    "Tag 3"
                }
                }
            };

            // Creating the ProductService object through the interface.
            IProductService productService = new ProductService();

            // Creating cloned copies of all original products.
            // The original collection remains unchanged.
            IList<Product> productsCopy = productService.CopyProducts(products);

            // Displaying all original products.
            Console.WriteLine("Original Products:");
            foreach(Product product in products) {
                productService.ShowProduct(product);
                Console.WriteLine("");
            }

        Console.WriteLine("");
        
        // Displaying all cloned products.
        Console.WriteLine("Copied Products:");
        foreach(Product product in productsCopy) {
            productService.ShowProduct(product);

            Console.WriteLine("");
        }

        // Testing Deep Copy behavior of the Tags collection.
        // Changing the first tag in the copied product.
        productsCopy[0].Tags[0] = "Changed Tag 1";

        Console.WriteLine("After changing tag 1 in productsCopy");

        // The original product's tag remains unchanged
        // because the cloned product has its own separate Tags list.
        Console.WriteLine("Product: {0}", products[0].Tags[0]);

        // The copied product displays the updated tag.
        Console.WriteLine("Product Copy: {0}", productsCopy[0].Tags[0]);
        
    }
}
