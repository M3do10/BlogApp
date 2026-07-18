using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Reflection.Metadata;

namespace ConsoleApp16
{
    internal class Program
    {
        static void Main()
        {
            using var context = new BlogDb();
            context.Database.EnsureCreated();
            bool exit = false;
            while (!exit)
            {


                Console.WriteLine("===== BLOG APP =====");
                Console.WriteLine("1. Add Post");
                Console.WriteLine("2. List Posts");
                Console.WriteLine("3. Search by Author");
                Console.WriteLine("4. Update Post Title");
                Console.WriteLine("5. Delete Post");
                Console.WriteLine("6. Exit");
                Console.Write("\nChoose an option: ");
                int input = int.Parse(Console.ReadLine());
                Console.Clear();


                switch (input)
                {
                    case 1:
                        Console.WriteLine("Adding a new post...");
                        Console.Write("Title: ");
                        string title = Console.ReadLine();

                        Console.Write("Content: ");
                        string content = Console.ReadLine();

                        Console.Write("Author: ");
                        string author = Console.ReadLine();

                        Console.Write("Views: ");
                        int views = int.Parse(Console.ReadLine());

                        var newPost = new BlogApp
                        {
                            title = title,
                            content = content,
                            author = author,
                            PublishedDate = DateTime.Now,
                            Views = views
                        };
                        context.posts.Add(newPost);

                            context.SaveChanges();
                            Console.WriteLine("Post added successfully!");

                        break;
                    case 2:
                        Console.WriteLine("Listing all posts...");
                        var postss = context.posts.ToList();
                        foreach (var post in postss)
                        {
                            Console.WriteLine($"Title: {post.title} \nContent: {post.content}\nAuthor: {post.author}, Published: {post.PublishedDate}, Views: {post.Views}");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Searching for a post by author...");
                        Console.WriteLine("Enter the author name:");
                        string authorName = Console.ReadLine();
                        var authorPosts = context.posts.Where(p => p.author == authorName).ToList();
                        if (authorPosts.Count > 0)
                        {
                            foreach (var post in authorPosts)
                            {
                                Console.WriteLine($"Title: {post.title}, Author: {post.author}, Published: {post.PublishedDate}, Views: {post.Views}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No posts found for the given author.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Update a post title...");
                        Console.WriteLine("Enter the post ID:");
                        int postId = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter the new title:");
                        string newTitle = Console.ReadLine();
                        var postToUpdate = context.posts.Find(postId);
                        if (postToUpdate != null)
                        {
                            postToUpdate.title = newTitle;
                            context.SaveChanges();
                            Console.WriteLine("Post title updated successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Post not found.");
                        }
                        break;

                    case 5:
                        Console.WriteLine("Delete a post...");
                        Console.WriteLine("Enter the post ID:");
                        int postIdToDelete = int.Parse(Console.ReadLine());
                        var postToDelete = context.posts.Find(postIdToDelete);
                        if (postToDelete != null)
                        {
                            context.posts.Remove(postToDelete);
                            context.SaveChanges();
                            Console.WriteLine("Post deleted successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Post not found.");
                        }
                        break;
                    case 6:
                        exit = true;
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid command. Use 'add' or 'list'.");
                        break;
                }
            }



        }


           public class BlogDb : DbContext {


            public DbSet<BlogApp> posts { get; set; }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=localhost;Database=BlogDb;Trusted_Connection=True;TrustServerCertificate=true"
                    );
          
            }
        }
    }
}
