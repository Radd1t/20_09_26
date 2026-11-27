namespace Core
{
    // Контракт: у сущности есть первичный ключ.
    public interface IPrimary
    {
        int Id { get; }
    }
}
