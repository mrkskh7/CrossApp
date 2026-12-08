using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class CachingBookCopyStore(IBookCopyStore inner) : IBookCopyStore
{
    private readonly IBookCopyStore _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    private readonly Dictionary<string, BookCopy?> _byId = new(StringComparer.OrdinalIgnoreCase);
    private IReadOnlyList<BookCopy>? _list;

    public int Hits { get; private set; }
    public int Misses { get; private set; }

    public BookCopy? GetById(string id)
    {
        if (_byId.TryGetValue(id, out var cached))
        {
            Hits++;
            return cached;
        }
        Misses++;
        return _byId[id] = _inner.GetById(id);
    }

    public IReadOnlyList<BookCopy> List()
    {
        if (_list is not null)
        {
            Hits++;
            return _list;
        }
        Misses++;
        return _list = _inner.List();
    }

    public void Add(BookCopy item)
    {
        _inner.Add(item);
        Invalidate();
    }

    public void Update(BookCopy item)
    {
        _inner.Update(item);
        Invalidate();
    }

    public bool Remove(string id)
    {
        bool removed = _inner.Remove(id);
        if (removed) Invalidate();
        return removed;
    }

    private void Invalidate()
    {
        _byId.Clear();
        _list = null;
    }
}