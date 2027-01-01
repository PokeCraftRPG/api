namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerRenamed(Name? Name) : DomainEvent;
