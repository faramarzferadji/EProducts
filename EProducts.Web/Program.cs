using EProducts.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure HttpClient for Auth API
builder.Services.AddHttpClient<IAuthService, AuthService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:AuthAPI"]!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure HttpClient for Products API
builder.Services.AddHttpClient<IProductService, ProductService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:ProductAPI"]!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure HttpClient for Shopping Cart API
builder.Services.AddHttpClient<ICartService, CartService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:ShoppingCartAPI"]!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure HttpClient for Order API
builder.Services.AddHttpClient<IOrderService, OrderService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:OrderAPI"]!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Register named HttpClient for OrderApi (for controllers using IHttpClientFactory)
builder.Services.AddHttpClient("OrderApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:OrderAPI"]!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Add Session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Add Session middleware
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
