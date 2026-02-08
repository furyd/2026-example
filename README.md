# 2026-example

A small, template-friendly .NET solution showing a minimal API with paging and scrolling patterns, plus domain services and tests. It is intended as a starting point for teams that want a clean separation between API, domain, and test layers.

## Projects

- `src/Example.Api`: Minimal API endpoints, validators, response models, and infrastructure (paging/scrolling, global exception handling).
- `src/Example.Domain`: Domain contracts and in-memory repositories used by the API.
- `tests/unit`: Unit tests for API and domain logic.
- `tests/functional`: Reqnroll functional tests that call the running API.
- `tests/behaviour`: Reqnroll behaviour tests.

## Run the API

From the repo root:

```bash
dotnet run --project src/Example.Api
```

By default, the API listens on the URLs configured in `src/Example.Api/Properties/launchSettings.json` and/or your environment.

## Run tests

### Unit tests

```bash
dotnet test tests/unit
```

### Functional tests (live API)

Functional tests hit a live endpoint. The base URL is configured via `runsettings/functional.runsettings` using the `FUNCTIONAL_TEST_BASE_URL` environment variable.

```bash
dotnet test tests/functional --settings runsettings/functional.runsettings
```

Make sure the API is running at the URL configured in `FUNCTIONAL_TEST_BASE_URL` before you run the functional tests.

### Behaviour tests

```bash
dotnet test tests/behaviour
```

## Key API patterns

- **Paging**: `GET /people/page/{pageNumber}?page-number={n}&page-size={m}` returns a page of results and paging link headers.
- **Scrolling**: `GET /people?page-size={m}` returns a page of results and a continuation token in `x-scroll-token`.
- **Validation**: FluentValidation is used for request and parameter validation.
- **Errors**: A global exception handler returns RFC 7807 ProblemDetails responses.