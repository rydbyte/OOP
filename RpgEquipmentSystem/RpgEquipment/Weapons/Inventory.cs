public class Inventory
{
    private List<Weapon> weapons = [];
    public int count { 
        get { return weapons.Count; }
    }

    public double weight { 
        get { return weapons.Sum(weapon => weapon.weight); }
    }


    public Inventory(){}
    public Inventory(List<Weapon> weapons)
    {
        this.weapons = weapons;
    }

    public void Add(Weapon weapon)
    {
        weapons.Add(weapon);
    }

    public void Remove(Weapon weapon)
    {
        if (weapons.Contains(weapon)){
            weapons.Remove(weapon);
        }
    }

    public void Clear()
    {
        weapons.Clear();
    }

    public List<Weapon> GetAllWeapons()
    {
        return weapons;
    }

    public List<Weapon> Shuffle()
    {
        Random random = new Random();

        for (int i = weapons.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (weapons[i], weapons[j]) = (weapons[j], weapons[i]);
        }

        return weapons;
    }

}