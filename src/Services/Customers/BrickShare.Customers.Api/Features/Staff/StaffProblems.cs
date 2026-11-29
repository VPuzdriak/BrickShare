using System;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BrickShare.Customers.Api.Features.Staff;

public static class StaffProblems
{
    public static ProblemHttpResult EmailRequired() =>
        TypedResults.Problem(
            title: "E-mail required",
            detail: "Send the e-mail address of an existing workforce user.",
            statusCode: StatusCodes.Status400BadRequest);

    public static ProblemHttpResult UserNotFound(string email) =>
        TypedResults.Problem(
            title: "Workforce user not found",
            detail: $"No workforce user has the e-mail {email}.",
            statusCode: StatusCodes.Status404NotFound);

    public static ProblemHttpResult RoleAlreadyAssigned() =>
        TypedResults.Problem(
            title: "Role already assigned",
            detail: "The user already has a staff role. Change it with PUT /staff/{id}/role.",
            statusCode: StatusCodes.Status409Conflict);

    public static ProblemHttpResult StaffNotFound(Guid id) =>
        TypedResults.Problem(
            title: "Staff member not found",
            detail: $"No staff member with id {id} exists.",
            statusCode: StatusCodes.Status404NotFound);
}