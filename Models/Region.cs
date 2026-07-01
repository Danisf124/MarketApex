
namespace MarketApex.Models
{
    public class Region
    {
        //private string _name;

        //private bool _haveCost; // Is have a cost to sea

        //private Company? _mainCompany // Company that control region

        public enum Landscape
        {
            plain,
            forest,
            mountain,
        }

        private Landscape _landscapeType;

        public Region(string name, bool haveCost, Landscape landscapeType)
        {
            Name =  name;
            HaveCost = haveCost;
            LandscapeType = landscapeType;
            // MainCompany = null;

        }

        public int Id {get; private set;}

        public string Name {get; set;}

        public bool HaveCost {get; set;}

        //public Company? MainCompany {get; set;}

        public Landscape LandscapeType {get; set;}

    }   
}