public enum SwordType {Unknown, ShortSword, LongSword, GreatSword};
public class Sword: Weapon
{
    public SwordType SwordType { get; set; } = SwordType.ShortSword;

    public Sword(int id)
    {
        this.id = id;
    }

    override public string DescribeAbility()
    {
        return SwordType switch
        {
            SwordType.GreatSword => "heavy cleave.",
            SwordType.ShortSword => "quick slash",
            SwordType.LongSword => "balanced strike",
            _ => "Ability unknown",
        };
    }
}