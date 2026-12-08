using System.Globalization;
using System.Text;
using Cli;
using Core.Abstractions;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine("CrossApp — Лабораторна робота 5 (Студент: Сах Маркіян, група ФЕІ-34)");
Console.WriteLine("Предметна область: Бібліотека (IBookCopyStore + LendingService)\n");

Console.WriteLine("=== Лабораторна 5: сервісний шар, два сховища, ручний DI ===");

// Composition Root
IBookCopyStore inner = StoreFactory.Create(args);
var cache = new CachingBookCopyStore(inner);
IBookCopyStore store = cache;
var service = new LendingService(store);

Console.WriteLine($"Сховище: {inner.GetType().Name} (декоратор: {store.GetType().Name})");

Console.WriteLine("\n--- Сценарій 1: додати і видати примірник ---");
string sampleIsbn = "978-966-03-5548-1";
var created = service.AddBook(sampleIsbn);
service.IssueCopy(created.Id);
Console.WriteLine($"Додано та видано: {service.Find(created.Id)}");

Console.WriteLine($"\n--- Сценарій 2: усі примірники у сховищі ({service.All().Count}) ---");
foreach (var copy in service.All().Take(5))
    Console.WriteLine($"  {copy}");
if (service.All().Count > 5)
    Console.WriteLine($"  ... та ще {service.All().Count - 5} записів (останній: {service.All().Last()})");

Console.WriteLine("\n--- Сценарій 3: знайти за id і повернути ---");
var found = service.Find(created.Id); // повторний пошук -> Hit у кеші
Console.WriteLine($"Знайдено за id: {found}");
service.ReturnCopy(created.Id);
Console.WriteLine($"Після повернення: {service.Find(created.Id)}");

Console.WriteLine("\n--- Сценарій 4: відмови ---");
TryDo("Немає запису", () => service.IssueCopy("NOPE"));
TryDo("Дубль id", () => store.Add(created));

Console.WriteLine("\n--- Сценарій 5: пошук за умовою (Func) ---");
var issuedNow = service.Search(x => x.IsIssued);
Console.WriteLine($"Видані зараз: {issuedNow.Count}");
foreach (var item in issuedNow)
    Console.WriteLine($"  {item}");

var byIsbn = service.Search(x => x.Isbn == sampleIsbn); // повторний List() -> Hit у кеші
Console.WriteLine($"З ISBN {sampleIsbn}: {byIsbn.Count}");

Console.WriteLine($"\n--- Кеш: влучань {cache.Hits}, промахів {cache.Misses} ---");

static void TryDo(string title, Action action)
{
    try
    {
        action();
        Console.WriteLine($"  {title}: виняток НЕ спрацював!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  {title}: {ex.GetType().Name} — {ex.Message}");
    }
}