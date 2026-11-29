namespace ApiPractice.Shared;

public interface IValueRepository
{
    IEnumerable<int> GetAll();
}

// 1..53 in a scrambled order.
public class InMemoryValueRepository : IValueRepository
{
    public IEnumerable<int> GetAll() => Enumerable.Range(0, 53).Select(i => i * 17 % 53 + 1);
}
