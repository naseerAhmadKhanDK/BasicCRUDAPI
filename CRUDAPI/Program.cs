using System.Reflection.Metadata;
using Microsoft.AspNetCore;
using Swashbuckle.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
var blogs = new List<Blog>
{
    new Blog { Title = "Tech Blog", About= "A blog about technology" },
    new Blog {  Title = "Travel Blog", About = "A blog about travel" }
};
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "I am root!");
app.MapGet("/blogs", () =>
{
    return blogs;
});
app.MapGet("/blogs/{title}", (string title) =>
{
    var blog = blogs.Find(x => x.Title == title);
    if (blog is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(blog);

});
app.MapPost("/blogs", (Blog blog) =>
{
    blogs.Add(blog);
    return Results.Created($"/blogs/{blog.Title}", blog);

});
app.MapPut("/blogs/{title}", (string title, Blog updatedBlog) =>
{
    Blog? blog = blogs.Find(x => x.Title == title);
    if (blog is null)
    {
        return Results.NotFound();
    }
    blogs.Remove(blog);
    blogs.Add(updatedBlog);
    return Results.Ok(updatedBlog);
});
app.MapDelete("/blogs/{title}", (string title) =>
{
    Blog? blog = blogs.Find(x => x.Title == title);
    if (blog is null)
    {
        return Results.NotFound();
    }
    blogs.Remove(blog);
    return Results.NoContent();
});
app.Run();

public class Blog
{
    public required string Title { get; set; }
    public required string About { get; set; }

}