namespace PokeGame.Core.Forms.Events;

public sealed record FormBaseStatisticsChanged(BaseStatistics BaseStatistics) : DomainEvent;
