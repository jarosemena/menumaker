// Domain/ValueObjects/Slug.cs
using System.Text.RegularExpressions;
public class Slug : ValueObject
{
    public string Value { get; }

    private Slug(string value) => Value = value;

    public static Slug Create(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("Slug cannot be empty.");

        if (slug.Length < 3 || slug.Length > 63)
            throw new DomainException("Slug must be between 3 and 63 characters.");

        if (!Regex.IsMatch(slug, @"^[a-z0-9]+(?:-[a-z0-9]+)*$"))
            throw new DomainException("Slug can only contain lowercase letters, numbers, and hyphens.");

        return new Slug(slug);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}