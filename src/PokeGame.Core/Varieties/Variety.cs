using PokeGame.Core.Species;
using PokeGame.Core.Varieties.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

public sealed class Variety : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Variety";

  public new VarietyId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private SpeciesId? _speciesId;
  public SpeciesId SpeciesId => _speciesId ?? throw new InvalidOperationException("The variety has not been initialized.");
  public bool IsDefault { get; private set; }

  private Key? _key;
  public Key Key => _key ?? throw new InvalidOperationException("The variety has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public bool CanChangeForm { get; private set; }
  public GenderRatio? GenderRatio { get; private set; }
  public Genus? Genus { get; private set; }

  private readonly Dictionary<Guid, VarietyMove> _moves = [];
  public IReadOnlyDictionary<Guid, VarietyMove> Moves => _moves.AsReadOnly();

  public Variety() : base()
  {
  }

  public Variety(VarietyId varietyId, PokemonSpecies species, Key key, DateTime? createdOn = null, UserId? userId = null)
    : this(varietyId, species.Id, key, createdOn, userId)
  {
  }

  public Variety(VarietyId varietyId, SpeciesId speciesId, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(varietyId.StreamId)
  {
    WorldMismatchException.ThrowIfMismatch(this, speciesId);

    Raise(new VarietyCreated(speciesId, key), createdOn, userId);
  }
  private void Handle(VarietyCreated @event)
  {
    _speciesId = @event.SpeciesId;

    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new VarietyDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new VarietyDescribed(description), describedOn, userId);
    }
  }
  private void Handle(VarietyDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new VarietyRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(VarietyRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetDefault(bool isDefault = true, DateTime? changedOn = null, UserId? userId = null)
  {
    if (IsDefault != isDefault)
    {
      Raise(new VarietyDefaultChanged(isDefault), changedOn, userId);
    }
  }
  private void Handle(VarietyDefaultChanged @event)
  {
    IsDefault = @event.IsDefault;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new VarietyKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(VarietyKeyChanged @event)
  {
    _key = @event.Key;
  }

  public void SetTraits(bool canChangeForm, GenderRatio? genderRatio, Genus? genus, DateTime? changedOn = null, UserId? userId = null)
  {
    if (CanChangeForm != canChangeForm || !Equals(GenderRatio, genderRatio) || !Equals(Genus, genus))
    {
      Raise(new VarietyTraitsChanged(canChangeForm, genderRatio, genus), changedOn, userId);
    }
  }
  private void Handle(VarietyTraitsChanged @event)
  {
    CanChangeForm = @event.CanChangeForm;
    GenderRatio = @event.GenderRatio;
    Genus = @event.Genus;
  }

  #region Moves
  public void AddMove(VarietyMove move, DateTime? addedOn = null, UserId? userId = null) => SetMove(Guid.NewGuid(), move, addedOn, userId);

  public VarietyMove FindMove(Guid id) => TryGetMove(id) ?? throw new InvalidOperationException($"The move 'Id={id}' was not found on variety '{this}'.");

  public bool HasMove(Guid id) => _moves.ContainsKey(id);

  public void RemoveMove(Guid id, DateTime? removedOn = null, UserId? userId = null)
  {
    if (HasMove(id))
    {
      Raise(new VarietyMoveRemoved(id), removedOn, userId);
    }
  }
  private void Handle(VarietyMoveRemoved @event)
  {
    _moves.Remove(@event.Id);
  }

  public void SetMove(Guid id, VarietyMove move, DateTime? changedOn = null, UserId? userId = null)
  {
    WorldMismatchException.ThrowIfMismatch(this, move.MoveId);

    VarietyMove? existingMove = TryGetMove(id);
    if (!Equals(existingMove, move))
    {
      if (existingMove is not null && !Equals(existingMove.MoveId, move.MoveId))
      {
        throw new ImmutablePropertyException<Guid>(this, existingMove.MoveId.EntityId, move.MoveId.EntityId, nameof(VarietyMove.MoveId));
      }
      else if (_moves.Any(pair => pair.Key != id && pair.Value.Equals(move)))
      {
        throw new DuplicateVarietyMoveException(this, id, move);
      }

      Raise(new VarietyMoveChanged(id, move), changedOn, userId);
    }
  }
  private void Handle(VarietyMoveChanged @event)
  {
    _moves[@event.Id] = @event.Move;
  }

  public VarietyMove? TryGetMove(Guid id) => _moves.GetValueOrDefault(id);
  #endregion

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
