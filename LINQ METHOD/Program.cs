namespace LINQ_METHOD
{
	internal class Program
	{
		static DateTime RandomDate(Random random)
		{
			DateTime start = DateTime.Now.AddMonths(-12);
			int range = (DateTime.Now - start).Days;
			return start.AddDays(random.Next(range));
		}
		static void Main(string[] args)
		{
			Random r = new Random();
			var clients = Enumerable.Range(1, r.Next(5, 16)).Select(i => new Client
			{
				ClientID = i,
				Name = $"Client {i}"
			}
			).ToList();

			clients.ForEach(client =>
			{
				client.Orders = Enumerable.Range(1, r.Next(1, 6)).Select(_ => new Order
				{
					Price = r.Next(50, 500),
					OrderDate = RandomDate(r)
				}).ToList();
			});

			var Order_ammount = clients.Sum(a=> a.Orders.Count);

			Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Total ammount of Orders from all clients:");
			Console.ResetColor();
            Console.WriteLine(Order_ammount);

			var MostSpent = clients.OrderByDescending(c => c.Orders.Sum(o => o.Price)).First();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Client who spent the most money: ");
            Console.ResetColor();
            Console.WriteLine(MostSpent);

            var All_Clients = clients.Select(c => c.ToString()).Aggregate((c1, c2) => c1 + "\n" + c2);

            Console.WriteLine(All_Clients);

            var ExpensiveOrders = clients.Select(c => c.Orders).Select(o => o.OrderByDescending(o1 => o1.Price).First());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("All the most expensive orders of the Clients:\n");
            Console.ResetColor();
            Console.WriteLine(ExpensiveOrders.Select(eo => eo.ToString()).Aggregate((s1, s2) => s1 + s2));

			var OrdersPriceMore1000_OrdersMoreThan2 = clients.Where(c => c.Orders.Sum(p => p.Price) > 1000 && c.Orders.Count >= 2).ToArray();

			var text = OrdersPriceMore1000_OrdersMoreThan2.Select(o=> $"Client Name: {o.Name}\nTotal price: {o.Orders.Sum(p => p.Price)} & Order ammount: {o.Orders.Count}\n\n").Aggregate((o1, o2) => o1 + o2);

            Console.WriteLine(text);

			var Orders = clients.SelectMany(c => c.Orders).ToArray();

			var Group = Orders.GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month }).Select(g => new
			{
				Year = g.Key.Year,
				Month = g.Key.Month,
				NumberOfOrders = g.Count(),
				TotalAmmount = g.Sum(o => o.Price)
			}).ToList();

			foreach (var group in Group)
			{
                Console.WriteLine(group);
			}

        }
	}
}
