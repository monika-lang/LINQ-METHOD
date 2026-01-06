using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_METHOD
{
	internal class Client
	{
		public string Name { get; set; }
		public int ClientID { get; set; }

		public List<Order> Orders { get; set; }

		public Client() { }

        public override string ToString()
        {
			string result = $@"
Name: {Name}
Client ID : {ClientID}
Order Ammount: {Orders.Count}
Order Price Average: {Orders.Average(o=> o.Price)}
";
			
			return result;
        }

	}
}
