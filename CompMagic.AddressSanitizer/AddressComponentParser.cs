using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer;

public class AddressComponentParser<TSanitizableAddress>
where TSanitizableAddress : ISanitizableAddress
{
    public AddressComponentParser(TSanitizableAddress sanitizableAddress)
    {
        
    }
}