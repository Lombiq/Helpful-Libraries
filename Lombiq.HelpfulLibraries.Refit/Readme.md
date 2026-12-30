# Lombiq Helpful Libraries - Refit Libraries for Orchard Core

## About

Adds helpers for working with the [Refit](https://github.com/reactiveui/refit) RESTful API consumer library.

For general details about and on using the Helpful Libraries see the [root Readme](../Readme.md).

## Refit 17 migration

The reflection packages retain APIs such as `RestService.For` and `AddRefitClient`, but Refit 17 changes the default JSON
behavior, including enum serialization, numbers in strings, and `object` values. Configure serialization explicitly if
your API relies on the earlier defaults, and review the [Refit migration guide](https://github.com/reactiveui/refit/blob/main/docs/breaking-changes.md#v17xx).

## Refit 18 migration

Refit 18 bounds response reads by default and adds limits to pagination. If your client reads large responses or follows
paginated results across hosts, review the [Refit 18 release notes](https://github.com/reactiveui/refit/releases/tag/v18.0.0)
and [Refit 18.1 release notes](https://github.com/reactiveui/refit/releases/tag/v18.1.0) before upgrading.

## Helpers

- `RefitHelper`: Adds shortcuts for creating Refit API clients from interfaces. (Note: as of OC 2.0 `Newtonsoft.Json` has been deprecated so methods like `RefitHelper.WithNewtonsoftJson<T>()` are marked obsolete.)

## Models

- `SimpleTextResponse`: An simplified container for the content, headers and some other metadata from `ApiResponse<string>`. This way the `ApiResponse<string>` can be disposed early and doesn't have to be carried around which would be a potential memory leak risk.
