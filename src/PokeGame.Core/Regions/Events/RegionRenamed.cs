namespace PokeGame.Core.Regions.Events;

public sealed record RegionRenamed(Name? Name) : DomainEvent;
