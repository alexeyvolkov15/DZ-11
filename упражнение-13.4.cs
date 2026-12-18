using System;

class Building
{
    public int Number;
    public int Floors;

    public Building(int number, int floors)
    {
        Number = number;
        Floors = floors;
    }
}

class Buildings
{
    private Building[] buildings = new Building[10];

    public Building this[int index]
    {
        get { return buildings[index]; }
        set { buildings[index] = value; }
    }
}

class Program
{
    static void Main()
    {
        Buildings buildings = new Buildings();

        buildings[0] = new Building(1, 5);
        buildings[1] = new Building(2, 9);
        buildings[2] = new Building(3, 12);

        Console.WriteLine(buildings[0].Number);
        Console.WriteLine(buildings[0].Floors);

        Console.WriteLine(buildings[1].Number);
        Console.WriteLine(buildings[1].Floors);
    }
}