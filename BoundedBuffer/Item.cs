using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoundedBuffer
{
	public class Item
	{
		private static int _id = 0;
		public int Id { get; set; }
		public int Value { get; set; }
		public Item(int value)
		{
			Id = _id++;
			Value = value;
		}

		public override string ToString()
		{
			return $"ID: {Id}, Value: {Value}";
		}
	}
}
