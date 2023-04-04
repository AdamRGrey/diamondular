
using System.Collections.Generic;

namespace baros_circular
{
    class Worldstate
    {
        public List<voidTrader> VoidTraders { get; set; }
    }
    public class voidTrader
    {
        public List<voidTraderWare> Manifest { get; set; }
    }
    public class voidTraderWare
    {
        public string ItemType { get; set; }
        public int PrimePrice { get; set; }
        public int RegularPrice { get; set; }
    }
}