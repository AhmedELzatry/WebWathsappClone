using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebWathsappClone.Data;
using WebWathsappClone.Models;
using WebWathsappClone.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.Services.AddSignalR();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPermission", policy =>
    {
        policy.AllowAnyHeader()
            .AllowAnyMethod()
            .WithOrigins("https://yourdomain.com") // Update with your domain
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.MapHub<ChatHub>("/chatHub");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.UseCors("ClientPermission");


app.MapRazorPages()
   .WithStaticAssets();

//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

//    context.Database.Migrate();

//    foreach (var user in context.Users.ToList())
//    {
//        var userId = user.Id;

//        var contactUserIds = context.Users
//            .Where(u => u.Id != userId)
//            .Select(u => u.Id)
//            .ToList();

//        foreach (var contactUserid in contactUserIds)
//        {
//            context.Contacts.Add(new UserContact { OwnerId = userId, ContactUserId = contactUserid });
//        }

//        context.SaveChanges();
//    }
//}



app.Run();
