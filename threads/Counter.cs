public class Counter
{
    public int Value { get; private set; }

    public void Increment(int n) => Value += n;
    public void Decrement(int n) => Value -= n;
    public void Reset() => Value = 0;
}
