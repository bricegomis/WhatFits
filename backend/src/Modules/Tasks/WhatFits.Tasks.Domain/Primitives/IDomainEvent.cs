using MediatR;

namespace WhatFits.Tasks.Domain.Primitives;

/// <summary>
/// Marker interface for domain events.
/// Implements INotification so MediatR can dispatch them.
/// </summary>
public interface IDomainEvent : INotification;
