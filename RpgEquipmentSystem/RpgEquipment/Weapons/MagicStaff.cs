public class Staff : Weapon
{
    private readonly int maxMana = 700;
    private int baseMagicDamage = 0;
    private int magicMultiplier = 0;
    private bool isActivated = false;

    public int MaxMana {get {return maxMana;}}
    public int BaseMagicDamage {get => baseMagicDamage; set => baseMagicDamage = value;}
    public int MagicMultiplier { get => magicMultiplier; set => magicMultiplier = value; }
    public int TotalMagicDamage {get => baseMagicDamage * magicMultiplier;}
    public bool IsActivated {get => isActivated;}

    public Staff(int id)
    {
        this.id = id;
    }

    public string GetMagicInfo() => $"Magic Damage: {baseMagicDamage * magicMultiplier}";
    override public string DescribeAbility() => $"Max Mana {maxMana}"; 
    public void ToggleActivation() => isActivated = !isActivated;
}