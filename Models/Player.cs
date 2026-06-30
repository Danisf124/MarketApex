
namespace MarketApex.Models
{
    public class Player
    {
        private string _name;

        private string _email;

        private string _passwordHash;

        public Player(string name, string email, string password)
        {
            Name = name;
            Email = email;
            //Password hashing.
        }

        public string Name {get; set;}

        public string Email {get; set;}

        public string PasswordHash {get; set;}


    }
}