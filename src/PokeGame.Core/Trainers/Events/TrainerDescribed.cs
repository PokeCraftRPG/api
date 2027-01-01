namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerDescribed(Description? Description) : DomainEvent;
