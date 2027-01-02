using PokeGame.Core.Regions;
using PokeGame.Core.Species.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Species;

public sealed class PokemonSpecies : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Species";

  public new SpeciesId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private Number? _number;
  public Number Number => _number ?? throw new InvalidOperationException("The species has not been initialized.");
  public SpeciesCategory Category { get; private set; }

  private Key? _key;
  public Key Key => _key ?? throw new InvalidOperationException("The species has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  private Friendship? _baseFriendship;
  public Friendship BaseFriendship => _baseFriendship ?? throw new InvalidOperationException("The species has not been initialized.");
  private CatchRate? _catchRate;
  public CatchRate CatchRate => _catchRate ?? throw new InvalidOperationException("The species has not been initialized.");
  public GrowthRate GrowthRate { get; private set; }

  private SpeciesEggs? _eggs;
  public SpeciesEggs Eggs => _eggs ?? throw new InvalidOperationException("The species has not been initialized.");

  private readonly Dictionary<RegionId, Number> _regionalNumbers = [];
  public IReadOnlyDictionary<RegionId, Number> RegionalNumbers => _regionalNumbers.AsReadOnly();

  public PokemonSpecies() : base()
  {
  }

  public PokemonSpecies(
    SpeciesId speciesId,
    Number number,
    SpeciesCategory category,
    Key key,
    Friendship? baseFriendship = null,
    CatchRate? catchRate = null,
    GrowthRate growthRate = default,
    SpeciesEggs? eggs = null,
    DateTime? createdOn = null,
    UserId? userId = null) : base(speciesId.StreamId)
  {
    if (!Enum.IsDefined(category))
    {
      throw new ArgumentOutOfRangeException(nameof(category));
    }

    Raise(new SpeciesCreated(number, category, key, baseFriendship ?? new(), catchRate ?? new(), growthRate, eggs ?? new()), createdOn, userId);
  }
  private void Handle(SpeciesCreated @event)
  {
    _number = @event.Number;
    Category = @event.Category;

    _key = @event.Key;

    _baseFriendship = @event.BaseFriendship;
    _catchRate = @event.CatchRate;
    GrowthRate = @event.GrowthRate;

    _eggs = @event.Eggs;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new SpeciesDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new SpeciesDescribed(description), describedOn, userId);
    }
  }
  private void Handle(SpeciesDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new SpeciesRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(SpeciesRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetBreeding(SpeciesEggs eggs, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Eggs, eggs))
    {
      Raise(new SpeciesBreedingChanged(eggs), changedOn, userId);
    }
  }
  private void Handle(SpeciesBreedingChanged @event)
  {
    _eggs = @event.Eggs;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new SpeciesKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(SpeciesKeyChanged @event)
  {
    _key = @event.Key;
  }

  public void SetProgression(Friendship baseFriendship, CatchRate catchRate, GrowthRate growthRate, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Enum.IsDefined(growthRate))
    {
      throw new ArgumentOutOfRangeException(nameof(growthRate));
    }

    if (!Equals(BaseFriendship, baseFriendship) || !Equals(CatchRate, catchRate) || !Equals(GrowthRate, growthRate))
    {
      Raise(new SpeciesProgressionChanged(baseFriendship, catchRate, growthRate), changedOn, userId);
    }
  }
  private void Handle(SpeciesProgressionChanged @event)
  {
    _baseFriendship = @event.BaseFriendship;
    _catchRate = @event.CatchRate;
    GrowthRate = @event.GrowthRate;
  }

  #region Regional Numbers
  public Number FindRegionalNumber(Region region) => FindRegionalNumber(region.Id);
  public Number FindRegionalNumber(RegionId regionId)
    => TryGetRegionalNumber(regionId) ?? throw new InvalidOperationException($"The regional 'RegionId={regionId}' number was not found on species '{this}'.");

  public bool HasRegionalNumber(Region region) => HasRegionalNumber(region.Id);
  public bool HasRegionalNumber(RegionId regionId)
  {
    WorldMismatchException.ThrowIfMismatch(this, regionId);

    return _regionalNumbers.ContainsKey(regionId);
  }

  public void RemoveRegionalNumber(Region region, DateTime? removedOn, UserId? userId = null)
  => RemoveRegionalNumber(region.Id, removedOn, userId);
  public void RemoveRegionalNumber(RegionId regionId, DateTime? removedOn, UserId? userId = null)
  {
    WorldMismatchException.ThrowIfMismatch(this, regionId);

    if (_regionalNumbers.ContainsKey(regionId))
    {
      Raise(new SpeciesRegionalNumberRemoved(regionId), removedOn, userId);
    }
  }
  private void Handle(SpeciesRegionalNumberRemoved @event)
  {
    _regionalNumbers.Remove(@event.RegionId);
  }

  public void SetRegionalNumber(Region region, Number number, DateTime? changedOn = null, UserId? userId = null)
  => SetRegionalNumber(region.Id, number, changedOn, userId);
  public void SetRegionalNumber(RegionId regionId, Number number, DateTime? changedOn = null, UserId? userId = null)
  {
    WorldMismatchException.ThrowIfMismatch(this, regionId);

    if (!_regionalNumbers.TryGetValue(regionId, out Number? existingNumber) || !Equals(existingNumber, number))
    {
      Raise(new SpeciesRegionalNumberChanged(regionId, number), changedOn, userId);
    }
  }
  private void Handle(SpeciesRegionalNumberChanged @event)
  {
    _regionalNumbers[@event.RegionId] = @event.Number;
  }

  public Number? TryGetRegionalNumber(Region region) => TryGetRegionalNumber(region.Id);
  public Number? TryGetRegionalNumber(RegionId regionId)
  {
    WorldMismatchException.ThrowIfMismatch(this, regionId);

    return _regionalNumbers.GetValueOrDefault(regionId);
  }
  #endregion

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
