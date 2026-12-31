namespace PokeGame.Core;

public sealed class UserId
{
  private const char ScopeSeparator = '|';
  private const string RealmType = "Realm";
  private const string UserType = "User";

  public string Value { get; }

  public Guid? RealmId { get; }
  public Guid EntityId { get; }

  public UserId(Guid entityId, Guid? realmId = null)
  {
    List<string> values = new(capacity: 2);
    if (realmId.HasValue)
    {
      values.Add(new EntityKey(RealmType, realmId.Value).ToString());
    }
    values.Add(new EntityKey(UserType, entityId).ToString());
    Value = string.Join(ScopeSeparator, values);

    RealmId = realmId;
    EntityId = entityId;
  }

  public static UserId Parse(string value)
  {
    string[] values = value.Split(ScopeSeparator);
    if (values.Length > 2)
    {
      throw new ArgumentException("The value is not a valid user identifier.", nameof(value));
    }

    EntityKey? realm = values.Length == 2 ? EntityKey.Parse(values.First(), RealmType) : null;
    EntityKey user = EntityKey.Parse(values.Last(), UserType);

    return new UserId(user.Id, realm?.Id);
  }

  public override bool Equals(object? obj) => obj is UserId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
