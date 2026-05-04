using Microsoft.EntityFrameworkCore;

using HastkalaHub.Data;



var builder = WebApplication.CreateBuilder(args);



// Database Connection

builder.Services.AddDbContext<ApplicationDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



// ૧. સેશન કન્ફિગુર કરો (Logout અને Login માટે)

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options => {

    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;

});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())

{

    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();

}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();



// ૨. સેશન વાપરવા માટે આ લાઈન જરૂરી છે

app.UseSession();



//
// Minimal route protection middleware: restrict certain pages to authenticated users
//
app.Use(async (context, next) =>
{

    var path = context.Request.Path.Value ?? "";

// Allow static content

    if (path.StartsWith("/lib") || path.StartsWith("/css") || path.StartsWith("/js") || path.StartsWith("/images") || path.StartsWith("/favicon"))

    {

        await next();

        return;

    }



    // Public pages

    var publicPrefixes = new[] {

        "/", "/Home", "/Home/Index", "/Home/About", "/Home/Contact",

        "/Account/Login", "/Account/Register", "/Account/ForgotPassword", "/Account/ResetPassword",

        // Allow Admin login endpoint so middleware does not redirect /Admin/Login -> /Admin/Login (redirect loop)
        "/Admin/Login", "/Admin/Logout"

    };



    bool isPublic = publicPrefixes.Any(p => path.Equals(p, StringComparison.OrdinalIgnoreCase) || path.StartsWith(p + "/", StringComparison.OrdinalIgnoreCase));



    if (isPublic)

    {

        await next();

        return;

    }



    // Allow Admin area when admin session present

    if (path.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))

    {

        var admin = context.Session.GetString("AdminLogin");

        if (admin == "true")

        {

            await next();

            return;

        }

        context.Response.Redirect("/Admin/Login");

        return;

    }



    // Protected user pages

    if (path.StartsWith("/Product", StringComparison.OrdinalIgnoreCase)

        || path.StartsWith("/Wishlist", StringComparison.OrdinalIgnoreCase)

        || path.StartsWith("/Cart", StringComparison.OrdinalIgnoreCase)

        || path.StartsWith("/Account/EditProfile", StringComparison.OrdinalIgnoreCase))

    {

        var userId = context.Session.GetInt32("UserId");

        if (userId == null)

        {

            context.Response.Redirect("/Account/Login");

            return;

        }

    }



    await next();

});



app.UseAuthorization();



// Default Route

app.MapControllerRoute(

    name: "default",

    pattern: "{controller=Home}/{action=Index}/{id?}");



app.Run();