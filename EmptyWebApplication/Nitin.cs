using Infrastructor;
using Infrastructor.Models;

namespace EmptyWebApplication
{
    public class Nitin
    {
        int order;
        
        public Nitin()
        {
            using var context = new IntegrateDbContext();
            int order = context.LogNlbigInts.Where(x => x.LogId == 74).Select(x => x.OrderId).First();            
        }

        public int Order
        {
            get
            {
                using var context = new IntegrateDbContext();
                return context.LogNlbigInts.Where(x => x.LogId == 74).Select(x => x.OrderId).First();
            }
        }
            
    }
}
