using Godot;

namespace DotsTest.scripts;

public static class CommandPallete
{
    internal static User UserOne = new User(Colors.Yellow, "Alpaca", 1);

    internal static User UserTwo = new User(Colors.Orange, "Madurai", 2);

    internal static User UserThree = new User(Colors.Lime, "Oxxxymiron", 3);

    internal static User UserFour = new User(Colors.DarkGreen, "Zamay", 4);

    internal static User UserFive = new User(Colors.Blue, "Chinazes", 5);
    
    internal static User UserSix = new User(Colors.Lavender, "Turkman", 6);
    
    internal static User UserSeven = new User(Colors.Gold, "Kem", 7);
    
    internal static User UserEight = new User(Colors.DarkRed, "Ultima thule", 8);

    internal static User GetUserByID(int userID)
        => userID switch
        {
            1 => UserOne,
            2 => UserTwo,
            3 => UserThree,
            4 => UserFour,
            5 => UserFive,
            6 => UserSix,
            7 => UserSeven,
            8 => UserEight,
            _ => UserOne,
        };

}

public class User(Color userColor, string userName, int fraction)
{
    public string Name = userName;
    public int Fraction = fraction;
    public Color UserColor = userColor;
    public int WarWith;
}