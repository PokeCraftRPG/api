namespace PokeGame.Core.Regions.Events;

public sealed record RegionUniqueNameChanged(UniqueName UniqueName) : DomainEvent;
