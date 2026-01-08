using Microsoft.AspNetCore.Diagnostics;
using MovieRental.Customer;
using MovieRental.Data;
using MovieRental.Movie;
using MovieRental.PaymentProviders;
using MovieRental.Rental;
using MovieRental.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddEntityFrameworkSqlite().AddDbContext<MovieRentalDbContext>();

builder.Services.AddScoped<IMovieFeatures, MovieFeatures>();
///Rental feature services need to be defined as scoped because of dbContext access, which by default is also scoped
builder.Services.AddScoped<IRentalFeatures, RentalFeatures>();
//created service for customer creation and proper listing
builder.Services.AddScoped<ICustomerFeatures, CustomerFeatures>();

//registering payment providers
builder.Services.AddScoped<IPaymentProvider, MbWayProvider>();
builder.Services.AddScoped<IPaymentProvider, PayPalProvider>();
builder.Services.AddScoped<IPaymentProviderFactory, PaymentProviderFactory>();

//created service for price calculation of rentals
builder.Services.AddScoped<IPricingService, PricingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//adding ASP.NET Core built-in exception handler
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var errorFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (errorFeature != null)
        {
            var ex = errorFeature.Error;

            var response = new
            {
                message = "An unexpected error occurred.",
                exceptionType = ex.GetType().Name,
                #if DEBUG
                details = ex.ToString() // includes stack trace
                #endif
            };

            context.Response.ContentType = "application/json";

            // map different exception types to different status codes
            context.Response.StatusCode = ex switch
            {
                KeyNotFoundException => 404,
                UnauthorizedAccessException => 401,
                ArgumentException => 400,
                _ => 500
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    });
});

using (var client = new MovieRentalDbContext())
{
	client.Database.EnsureCreated();
}

app.Run();
