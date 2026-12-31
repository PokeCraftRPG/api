namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class UserIdTests
{
  [Fact(DisplayName = "ctor: it should construct a user identifier without a realm.")]
  public void Given_EntityId_When_ctor_Then_UserWithoutRealm()
  {
    Guid entityId = Guid.NewGuid();

    UserId userId = new(entityId);

    Assert.Equal(entityId, userId.EntityId);
    Assert.Null(userId.RealmId);
    Assert.StartsWith("User:", userId.Value);
    Assert.Equal(userId.Value, userId.ToString());
  }

  [Fact(DisplayName = "ctor: it should construct a user identifier scoped to a realm.")]
  public void Given_RealmId_When_ctor_Then_ScopedUser()
  {
    Guid entityId = Guid.NewGuid();
    Guid realmId = Guid.NewGuid();

    UserId userId = new(entityId, realmId);
    UserId parsed = UserId.Parse(userId.Value);

    Assert.Equal(entityId, userId.EntityId);
    Assert.Equal(realmId, userId.RealmId);
    Assert.StartsWith("Realm:", userId.Value);
    Assert.Contains("|User:", userId.Value);
    Assert.Equal(userId, parsed);
    Assert.Equal(userId.GetHashCode(), parsed.GetHashCode());
  }

  [Fact(DisplayName = "Parse: it should round-trip an unscoped user identifier.")]
  public void Given_UnscopedValue_When_Parse_Then_RoundTrips()
  {
    UserId original = new(Guid.NewGuid());

    UserId parsed = UserId.Parse(original.Value);

    Assert.Equal(original, parsed);
    Assert.Null(parsed.RealmId);
    Assert.Equal(original.EntityId, parsed.EntityId);
  }

  [Fact(DisplayName = "Equals: it should compare the serialized value.")]
  public void Given_UserIds_When_Equals_Then_ValueCompared()
  {
    Guid entityId = Guid.NewGuid();
    UserId left = new(entityId);
    UserId same = new(entityId);
    UserId other = new(Guid.NewGuid());
    UserId scoped = new(entityId, Guid.NewGuid());

    Assert.Equal(left, same);
    Assert.Equal(left.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(left, other);
    Assert.NotEqual(left, scoped);
    Assert.False(left.Equals(left.Value));
    Assert.False(left.Equals(null));
  }

  [Theory(DisplayName = "Parse: it should throw ArgumentException when the value is invalid.")]
  [InlineData("")]
  [InlineData("User")]
  [InlineData("Role:AAAAAAAAAAAAAAAAAAAAAA")]
  [InlineData("Realm:AAAAAAAAAAAAAAAAAAAAAA|User:AAAAAAAAAAAAAAAAAAAAAA|Extra:AAAAAAAAAAAAAAAAAAAAAA")]
  public void Given_InvalidValue_When_Parse_Then_ArgumentException(string value)
  {
    Assert.Throws<ArgumentException>(() => UserId.Parse(value));
  }
}
