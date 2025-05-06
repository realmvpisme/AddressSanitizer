using CompMagic.AddressSanitizer.Interfaces;

namespace CompMagic.AddressSanitizer;

public class AddressSanitizer
{
    private ISanitizableAddress? _source;
    private ISanitizableAddress? _target;
    
    public TSanitizedAddress Sanitize<TSanitizableAddress, TSanitizedAddress>(TSanitizableAddress sanitizableAddress)
        where TSanitizableAddress : ISanitizableAddress
        where TSanitizedAddress : ISanitizedAddress
    {
        _source = sanitizableAddress;
    }
}