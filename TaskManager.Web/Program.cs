var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// 👉 API base URL
builder.Services.AddHttpClient("TasksApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5237/"); 
});

builder.Services.AddScoped<ITasksApiClient, TasksApiClient>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
