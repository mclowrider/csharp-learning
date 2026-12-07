
Console.WriteLine("Please set a new password:\n(password may only contain digits, uppercase, and lowercase letters, with a length of 8-16 characters)\n");
Password userPassword = new(Console.ReadLine());
Console.WriteLine($"Validity = {userPassword.IsValid}, password = {userPassword.GetPassword()}");




public class PasswordValidator
{
    protected static string? _password { get; set; }

    public string GetPassword() => _password;

    public static bool Validate(string? password)
    {
        if (password == null) 
        {
            return false;
        }
        bool hasUppercase = false;
        bool hasLowercase = false;
        bool hasDigit = false;
        bool hasSpecial = false;
        int count = 0;
        foreach (char symbol in password)
        {
            count++;
            if (char.IsUpper(symbol))
            {
                hasUppercase = true;
            }
            else if (char.IsLower(symbol))
            {
                hasLowercase = true;
            }
            else if (char.IsDigit(symbol))
            {
                hasDigit = true;
            }
            else
            {
                hasSpecial = true;
                break;
            }
        }
        if (count < 8 || count > 16) return false;
        if (hasUppercase && hasLowercase && hasDigit && !hasSpecial)
        {
            _password = password;
            Console.WriteLine("Password is valid.");
            return true;
        }
        else
        {
            Console.WriteLine("Invalid password. Please only use lowercase, uppercase letters and digits.");
            return false;
        }
    }
}

public class Password : PasswordValidator 
{
    public bool IsValid {get; private set;}
    public Password(string pwd)
    {
        _password = pwd;
        IsValid = Validate(_password);
    }
}