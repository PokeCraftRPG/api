namespace PokeGame.Core.Regions.Events;

public sealed record RegionCreated(UniqueName UniqueName) : DomainEvent;
