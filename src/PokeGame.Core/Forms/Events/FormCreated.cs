using PokeGame.Core.Species;
using PokeGame.Core.Varieties;

namespace PokeGame.Core.Forms.Events;

public sealed record FormCreated(SpeciesId SpeciesId, VarietyId VarietyId, Key Key) : DomainEvent;
