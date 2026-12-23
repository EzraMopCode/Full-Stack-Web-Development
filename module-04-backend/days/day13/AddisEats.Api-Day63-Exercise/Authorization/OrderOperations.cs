using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

// Named operations: nameof, never string literals — a misspelt
// name matches nothing, and nothing means denied, quietly.
public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read =
        new() { Name = nameof(Read) };
    public static readonly OperationAuthorizationRequirement Cancel =
        new() { Name = nameof(Cancel) };
    public static readonly OperationAuthorizationRequirement UpdateStatus =
        new() { Name = nameof(UpdateStatus) };
}
