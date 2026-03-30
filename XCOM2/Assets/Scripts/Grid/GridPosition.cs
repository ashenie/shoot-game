



public struct GridPosition
{
    public int x;
    public int z;
    public GridPosition(int x, int z)
    {
        this.x = x;
        this.z = z;
    }

    public override bool Equals(object obj)
    {
        return base.Equals(obj);
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public override string ToString()
    {
        return $"x:{x},z:{z}"; 
    }

    public static bool operator ==(GridPosition left, GridPosition right)
    {
        return left.x==right.x && left.z==right.z ;
    }

    public static bool operator !=(GridPosition left, GridPosition right)
    {
        return left.x!=right.x || left.z!=right.z ;
    }

    public static GridPosition operator +(GridPosition left, GridPosition right)
    {
        return new GridPosition(left.x+right.x, left.z+right.z);
    }
    public static GridPosition operator -(GridPosition left, GridPosition right)
    {
        return new GridPosition(left.x - right.x, left.z - right.z);
    }
}
