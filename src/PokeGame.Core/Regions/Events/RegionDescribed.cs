namespace PokeGame.Core.Regions.Events;

public sealed record RegionDescribed(Description? Description) : DomainEvent;
