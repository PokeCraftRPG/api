namespace PokeGame.Core.Species.Events;

public sealed record SpeciesDescribed(Description? Description) : DomainEvent;
