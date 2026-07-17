using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Application.Internal.EventHandlers;

/// <summary>Marker interface for application-layer handlers that react to a specific <see cref="IEvent" /> type.</summary>
/// <typeparam name="TEvent">The type of domain event handled.</typeparam>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}