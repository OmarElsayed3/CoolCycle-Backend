using CoolCycle_Backend.Domain.Identity.Event;
using MediatR;

namespace CoolCycle_Backend.Application.Features.Identities.Users.Register;

/// <summary>
/// Handles the UserRegisteredDomainEvent.
/// After registration the account is PENDING ADMIN APPROVAL (EmailConfirmed = false).
/// The user cannot log in until an admin confirms the account via
/// POST /Api/V1/users/{userId}/confirm-account.
/// No email verification is sent to the user — the admin is responsible for approval.
/// </summary>
public class UserRegisteredDomainEventHandler
    : INotificationHandler<UserRegisteredDomainEvent>
{
    public Task Handle(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        // Account is pending admin approval — no self-verification email is sent.
        // You can add an admin notification here (e.g. push, email to admin) if needed.
        return Task.CompletedTask;
    }
}
