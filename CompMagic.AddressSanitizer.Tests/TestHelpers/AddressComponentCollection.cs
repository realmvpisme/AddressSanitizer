using CompMagic.AddressSanitizer.Components;

namespace CompMagic.AddressSanitizer.Tests.TestHelpers;

internal class AddressComponentCollection
{
    public List<AddressComponent<string>> Components { get; } = new();

    public AddressComponentCollection AddComponent(string componentValue)
    {
        if (componentValue == null) throw new ArgumentNullException(nameof(componentValue));

        int currentComponentIndex = 0;
        int currentCharacterIndex = 0;

        if (Components.Count > 0)
        {
            var maxComponentIndex = Components.Max(x => x.Index);
            var maxCharacterIndex = Components.SelectMany(x => x.SubComponents).Max(x => x.CharacterIndex);

            currentComponentIndex = maxComponentIndex + 1;
            currentCharacterIndex = maxCharacterIndex + 1;
        }

        var splitComponentValue = componentValue.Split(" ");

        foreach (var value in splitComponentValue)
        {
            var componentValueCharacters = value.ToCharArray().ToList();
            var componentCharacters = new List<AddressSubComponent>();

            foreach (var character in componentValueCharacters)
            {
                componentCharacters.Add(new AddressSubComponent(character, currentCharacterIndex));
                currentCharacterIndex++;
            }

            var newComponent = new AddressComponent<string>(value, currentComponentIndex, componentCharacters);
            Components.Add(newComponent);
            currentComponentIndex++;
        }

        return this;
    }
}