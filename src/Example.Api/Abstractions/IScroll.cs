using Example.Api.Models;

namespace Example.Api.Abstractions;

public interface IScroll<TScrollResults, TModel> where TScrollResults : IScrollResults<TModel>
{
    Task<TScrollResults> Scroll(ScrollParameters parameters, CancellationToken cancellationToken);
}