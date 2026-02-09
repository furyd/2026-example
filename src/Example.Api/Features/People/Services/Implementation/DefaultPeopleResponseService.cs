using Example.Api.Constants;
using Example.Api.Features.People.Models.Responses;
using Example.Api.Features.People.Services.Interfaces;
using Example.Api.Models;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using Microsoft.AspNetCore.DataProtection;

namespace Example.Api.Features.People.Services.Implementation;

/// <summary>
/// Default implementation for building people response models.
/// </summary>
/// <param name="repository">Repository used to retrieve people.</param>
/// <param name="provider">Data protection provider for scroll tokens.</param>
public class DefaultPeopleResponseService(
    IPeopleReadRepository repository,
    IDataProtectionProvider provider) : IPeopleResponseService
{
    /// <inheritdoc />
    public async Task<PersonResponseModel?> RetrieveById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var person = await repository.RetrieveById(
            id,
            cancellationToken);

        if (person is null)
        {
            return null;
        }

        return new PersonResponseModel(
            person);
    }

    /// <inheritdoc />
    public async Task<PersonResponseModel?> RetrieveById(
        string id,
        CancellationToken cancellationToken = default)
    {
        var person = await repository.RetrieveById(
            id,
            cancellationToken);

        if (person is null)
        {
            return null;
        }

        return new PersonResponseModel(
            person);
    }

    /// <inheritdoc />
    public async Task<PeoplePagingResponseModel> Page(
        PageParameters parameters,
        CancellationToken cancellationToken = default)
    {
        var data = await repository.Page(
            parameters,
            cancellationToken);

        if (data.Results.Count == 0)
        {
            return new PeoplePagingResponseModel(
                data,
                []);
        }

        return new PeoplePagingResponseModel(
            data,
            data.Results.Select(Map));
    }

    /// <inheritdoc />
    public async Task<PeopleScrollingResponseModel> Scroll(
        ScrollParameters parameters,
        CancellationToken cancellationToken = default)
    {
        int? rowId = null;
        var protector = provider.CreateProtector(ProtectionPurposes.ScrollToken);

        if (parameters.Token is not null)
        {
            var unprotected = protector.Unprotect(parameters.Token);

            if (int.TryParse(
                unprotected,
                out var result))
            {
                rowId = result;
            }
        }

        var data = await repository.Scroll(
            rowId,
            parameters.PageSize,
            cancellationToken);

        if (data.Count == 0)
        {
            return new PeopleScrollingResponseModel(
                null,
                []);
        }

        var token = protector.Protect(data[^1].RowId.ToString());

        return new PeopleScrollingResponseModel(
            token,
            data.Select(Map));
    }

    private static PersonResponseModel Map(Person person) => new(person);
}