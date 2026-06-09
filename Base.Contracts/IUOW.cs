namespace Base.Contracts;

public interface IUOW
{
    Task<int> SaveChangesAsync();
}
