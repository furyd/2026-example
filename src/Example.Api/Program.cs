using System.Diagnostics.CodeAnalysis;
using Example.Api.Extensions;
using Example.Api.Features.People;
using Example.Api.Handlers;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.EnableScrolling();
builder.Services.EnablePaging();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.RegisterPeopleFeatureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();

app.AddPeople();

app.Run();

#pragma warning disable ASP0027 // Unnecessary public Program class declaration
[ExcludeFromCodeCoverage]//exclude from code coverage as this is the entry point of the application and doesn't contain any logic to be tested
public partial class Program;
#pragma warning restore ASP0027 // Unnecessary public Program class declaration