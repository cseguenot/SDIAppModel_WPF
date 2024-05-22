using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDIAppModel2.Model
{
	internal static class DALItems
	{
		private static readonly Dictionary<int, Item> _items = new Dictionary<int, Item>();

		static DALItems()
		{
			for (int i = 0; i<10; i++)
				_items.Add(i, new Item { Id = i, Label = $"Item {i}", Price = 10 * i });
		}

		public static List<Item> GetItems()
		{
			return _items.Values.ToList();
		}
		
		public static Item GetItem(int id)
		{
			return _items[id];
		}

		public static void CreateItem(Item item)
		{
			_items.Add(item.Id, item);
		}

		public static void UpdateItem(Item item)
		{
			_items[item.Id].Label = item.Label;
			_items[item.Id].Price = item.Price;
		}

		public static void DeleteItem(int id)
		{
			_items.Remove(id);
		}
	}
}
