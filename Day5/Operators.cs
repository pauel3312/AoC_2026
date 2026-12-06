namespace Day5;

public interface IOperator : IEquatable<IOperator>
{
    bool ConservesZero { get; }
    uint Execute(uint input);
    
    bool Eligible(uint input) => Execute(input) < 10000;
}

public sealed record Num(uint Val) : IOperator
{
    public bool ConservesZero => false;
    
    public uint Execute(uint input)
    {
        if (Val > 9) throw new Exception("Value must be less than 10");
        if (input == 0) return Val;
        return input * 10 + Val;
    }
    
    public override string ToString() => $"[{Val}]";
    
    public bool Equals(IOperator? other) => other is Num otherNum && Val == otherNum.Val;
    
    public override int GetHashCode() => (int)Val;
}

public sealed record Mul(uint Val) : IOperator
{
    public bool ConservesZero => true;
    
    public uint Execute(uint input)
    {
        if (Val > 9) throw new Exception("Value must be less than 10");
        return input * Val;
    }
    
    public override string ToString() => $"[*{Val}]";
    
    public bool Equals(IOperator? other) => other is Mul otherMul && Val == otherMul.Val;
    
    public override int GetHashCode() => (int)Val;
}

public sealed record Div(uint Val) : IOperator
{
    public bool ConservesZero => true;
    
    public uint Execute(uint input)
    {
        if (Val > 9) throw new Exception("Value must be less than 10");
        return input / Val;
    }
    
    public override string ToString() => $"[/{Val}]";
    
    public bool Equals(IOperator? other) => other is Div otherDiv && Val == otherDiv.Val;
    
    public override int GetHashCode() => (int)Val;
}

public sealed record Repl(uint In, uint Out) : IOperator
{
    public bool ConservesZero => In != 0;
    
    public uint Execute(uint input)
    {
        var number = "";
        foreach (var character in input.ToString())
        {
            if (character == In.ToString()[0])
                number += Out.ToString();
            else
                number += character;
        }
        
        return uint.Parse(number);
    }
    
    public override string ToString() => $"[{In}->{Out}]";
    
    public bool Equals(IOperator? other) => other is Repl otherRepl && In == otherRepl.In && Out == otherRepl.Out;
    
    public override int GetHashCode() => HashCode.Combine(In, Out);
}

public sealed record Oct : IOperator
{
    public bool ConservesZero => true;
    
    public uint Execute(uint input)
    {
        return uint.Parse(Convert.ToString(input, 8));
    }
    
    public override string ToString() => "[oct]";
    
    public bool Equals(IOperator? other) => other is Oct;
    
    public override int GetHashCode() => GetType().GetHashCode();
}

public sealed record Bksp : IOperator
{
    public bool ConservesZero => true;
    
    public uint Execute(uint input)
    {
        return input / 10;
    }
    
    public override string ToString() => "[bksp]";
    
    public bool Equals(IOperator? other) => other is Bksp;
    
    public override int GetHashCode() => GetType().GetHashCode();
}