using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoundedBuffer
{
	public class Experiment
	{
		Random rnd = new Random();
		static BoundedBuffer buffer;
		public void Producer()
		{
			Thread.Sleep(rnd.Next(20));
			Item item = new Item(rnd.Next());
			buffer.Insert(item);
		}

		public void Consumer()
		{
			Thread.Sleep(rnd.Next(10));
			Item dequeued = buffer.Take();
			Console.WriteLine(dequeued);
		}

		public void Start()
		{
			buffer = new BoundedBuffer(200);
			for (int i = 0; i < 4; i++)
			{
				Thread prodThread = new Thread(Producer);
				prodThread.Start();
			}
			for (int i = 0; i < 2; i++)
			{
				Thread conThread = new Thread(Consumer);
				conThread.Start();
			}
		}
	}
}
