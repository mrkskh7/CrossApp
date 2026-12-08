using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<BookCopy> BookCopies() =>
    [
        BookCopy.Create("C-001", "978-966-03-5548-1"),
        BookCopy.Create("C-002", "978-617-7764-11-3"),
        BookCopy.Create("C-003", "978-966-97925-0-6"),
        BookCopy.Create("C-004", "978-966-03-5548-1"),
        BookCopy.Create("C-005", "978-617-548-012-3"),
        BookCopy.Create("C-006", "978-617-7764-11-3"),
        BookCopy.Create("C-007", "978-966-10-4521-9"),
        BookCopy.Create("C-008", "978-966-97925-0-6"),
        BookCopy.Create("C-009", "978-617-679-334-2"),
        BookCopy.Create("C-010", "978-966-03-8812-3"),
        BookCopy.Create("C-011", "978-617-548-012-3"),
        BookCopy.Create("C-012", "978-966-10-4521-9"),
        BookCopy.Create("C-013", "978-617-679-334-2"),
        BookCopy.Create("C-014", "978-966-03-8812-3"),
        BookCopy.Create("C-015", "978-966-03-5548-1")
    ];
}