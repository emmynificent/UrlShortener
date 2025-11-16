using Microsoft.EntityFrameworkCore;
using urlshort.urlDbContext;
using urlshort.Models;
//using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var Connectionstring = builder.Configuration.GetConnectionString("shorter");
 
builder.Services.AddDbContext<shortDbContext>(options =>
{
    options.UseSqlServer(Connectionstring);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost ("/shorturl",  async(urlDto url, shortDbContext sdb, HttpContext ctx) =>
{
    if (!Uri.TryCreate(url.Url, UriKind.Absolute, out var inputUrl ))
        return Results.BadRequest("Invalid url has been provide");

    var random = new Random();
    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZaz";
    var ranStrin = new string(Enumerable.Repeat(chars, 8)
        .Select(x => x[random.Next(x.Length)]).ToArray());

    var sUrl = new UrlManagement()
    {
        Url = url.Url,
        ShortUrl = ranStrin
    };

    sdb.Urls.Add(sUrl);

    await sdb.SaveChangesAsync();

    var result = $"{ctx.Request.Scheme}://{ctx.Request.Host}/{sUrl.ShortUrl}";

    return Results.Ok(new shortUrlResponseDto()
    {
        Url = result
    });
});


app.MapFallback(async (shortDbContext sdb, HttpContext ctx) =>
{
    var path = ctx.Request.Path.ToUriComponent().Trim('/'); 
    var urlMatch = await sdb.Urls.FirstOrDefaultAsync(x =>

    x.ShortUrl.Trim() == path.Trim());

    if(urlMatch != null)
    {
        return Results.Redirect(urlMatch.Url);
    }
    else
    {
        return Results.BadRequest("Invalid Request");
    }
}
);

app.Run();































//app.MapPost("/shorturl", async(urlDto url, shortDbContext db, HttpContext ctx) =>
//{
//    //validating the input url
//    if (!Uri.TryCreate(url.Url, UriKind.Absolute, out var inputUrl:Uri?))

//        return Results.BadRequest("Invaild URL has been provided");

//    // creating the short version of provided url
//    var random = new Random();
//    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890@az";

//    var randomStr = new string(Enumerable.Repeat(chars, 8)
//        .Select(x:string => x[random.Next(x.Length)]).ToArray());

//    //mapping the shot with the long url
//    var sUrl = new UrlManagement()
//    {
//        Url = url.Url,
//        ShortUrl = randomStr
//    };
//    db.Add(sUrl);   
//    db.SaveChanges();

//    var result = $"{ctx.Request.Scheme}://{ctx.Request.Host}/{sUrl.ShortUrl}";

//    return result.Ok(new shortUrlResponseDto()
//    {
//        Url = result
//    });
//});

