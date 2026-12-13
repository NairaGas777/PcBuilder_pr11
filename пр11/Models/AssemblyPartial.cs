using System.Linq;

namespace PcBuilder
{
    public partial class assembly_
    {
        public decimal TotalPrice
        {
            get
            {
                return partassembly_.Sum(x => x.basepart_.price);
            }
        }

        public string PartsListText
        {
            get
            {
                return string.Join("\n", partassembly_.Select(x => $"• {x.basepart_.CategoryName}: {x.basepart_.name} — {x.basepart_.price:N0} руб."));
            }
        }
    }
}