namespace CompMagic.AddressSanitizer.Components;

public struct AddressSubComponent
{
    public AddressSubComponent(char character, int characterIndex)
    {
        Character = character;
        CharacterIndex = characterIndex;
    }
    public char Character { get; }
    public int CharacterIndex { get; }
}