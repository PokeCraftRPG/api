namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerUniqueNameChanged(UniqueName UniqueName) : DomainEvent;
