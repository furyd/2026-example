using Example.Api.Constants;
using Example.Api.Features.People.Models.Responses;
using Example.Api.Features.People.Services.Interfaces;
using Example.Api.Models;
using Example.Api.Validators;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using FluentValidation;
using Microsoft.AspNetCore.DataProtection;
using OneOf;

namespace Example.Api.Features.People.Services.Implementation;

/// <summary>
/// Default implementation for building people response models.
/// </summary>
/// <param name="repository">Repository used to retrieve people.</param>
/// <param name="provider">Data protection provider for scroll tokens.</param>
/// <param name="pageParametersValidator">Validator for paging parameters.</param>
/// <param name="scrollParametersValidator">Validator for scroll parameters.</param>
public class DefaultPeopleResponseService(
    IPeopleReadRepository repository,
    IDataProtectionProvider provider,
    PageParametersValidator pageParametersValidator,
    ScrollParametersValidator scrollParametersValidator) : IPeopleResponseService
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
    public async Task<OneOf<PeoplePagingResponseModel, Exception>> Page(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var parameters = new PageParameters(
            pageNumber,
            pageSize);

        var validationResult = await pageParametersValidator.ValidateAsync(
            parameters,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return new ValidationException(validationResult.Errors);
        }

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
    public async Task<OneOf<PeopleScrollingResponseModel, Exception>> Scroll(
        int pageSize,
        string? token = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new ScrollParameters(
            pageSize,
            token);

        var validationResult = await scrollParametersValidator.ValidateAsync(
            parameters,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return new ValidationException(validationResult.Errors);
        }

        int? rowId = null;
        var protector = provider.CreateProtector(ProtectionPurposes.ScrollToken);

        if (token is not null)
        {
            var unprotected = protector.Unprotect(token);

            if (int.TryParse(
                unprotected,
                out var result))
            {
                rowId = result;
            }
        }

        var data = await repository.Scroll(
            rowId,
            pageSize,
            cancellationToken);

        if (data.Count == 0)
        {
            return new PeopleScrollingResponseModel(
                null,
                []);
        }

        token = protector.Protect(data[^1].RowId.ToString());

        return new PeopleScrollingResponseModel(
            token,
            data.Select(Map));
    }

    private static PersonResponseModel Map(Person person) => new(person);
}