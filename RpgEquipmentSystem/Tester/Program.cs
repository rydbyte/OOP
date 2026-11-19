class Program
{
    static void Main()
    {
        Weapon weaponn = new Weapon();
        weaponn.weight = 3.5;

         Weapon weaponnn = new Weapon();
        weaponnn.weight = 1;

            Weapon weaponnnn = new Weapon();
        weaponnnn.weight = 2.25;
        
        Inventory inv = new Inventory();
        inv.Add(weapon: weaponn);
        inv.Add(weapon: weaponnn);
        inv.Add(weapon: weaponnnn);

        Console.Write(inv.weight);
        
    }
}
