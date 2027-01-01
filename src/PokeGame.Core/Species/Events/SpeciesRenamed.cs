namespace PokeGame.Core.Species.Events;

public sealed record SpeciesRenamed(Name? Name) : DomainEvent;
