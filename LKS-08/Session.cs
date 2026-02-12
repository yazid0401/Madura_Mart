using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LKS_08
{
    public static class Session
    {
        public static Employee LoggedInEmployee;
        public static List<TransProduct> transProducts = new List<TransProduct>();
    }

    public class TransProduct
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Specification { get; set; }
        public int Price { get; set; }
        public string ImagePath{ get; set; }

    }
}
