public abstract class Equipment
{
    public int id = 0;
    public string name = "";
    public string description = "";
    public double weight = 0.0;
    public decimal value = 0;
    public DateTime createdAt = DateTime.UnixEpoch;
    protected static readonly double marketFeePercentage = 10.0;

    public Equipment(){}
    public Equipment(int id, string name, string description, double weight, decimal value, DateTime createdAt)
    {
        this.id = id;
        this.name = name;
        this.description = description;
        this.weight = weight;
        this.value = value;
        this.createdAt = createdAt;
    }

    public string DisplayEntity(bool nameInfo, bool weightInfo)
    {
        if (nameInfo && weightInfo)
        {
            return $"Item: {id}, {name}, {weight}";
        }
        if (nameInfo && !weightInfo)
        {
            return $"Item: {id}, {name}";
        }
        if (!nameInfo && weightInfo)
        {
            return $"Item: {id}, {weight}";
        }

        return $"Item: {id}";
    }

    public string GetItemAge() => $"Age {createdAt.Day} days";
    public abstract string DescribeAbility();
}