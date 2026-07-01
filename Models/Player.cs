
namespace MarketApex.Models
{
    public class Player
    {
        //private string _name = string.Empty;

        //private string _email = string.Empty;

        //private string _passwordHash = string.Empty;

        public Player(string name, string email, string password)
        {
            Name = name;
            Email = email;
            //Password hashing.
        }

        public string Name {get; set;}

        public string Email {get; set;}

        public string PasswordHash {get; set;}

        public int Id {get; private set;}


    }
}