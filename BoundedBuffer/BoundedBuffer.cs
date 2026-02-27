using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BoundedBuffer
{
	public class BoundedBuffer
	{
		private Queue<Item> _buffer;
		private Semaphore _empty;
		private Semaphore _full;
		private Lock _lockObj;

		public BoundedBuffer(int max)
		{
			_buffer = new Queue<Item>(); 
			_lockObj = new Lock();
			_empty = new Semaphore(0, max);
			_full = new Semaphore(max, max);
		}
		public void Insert(Item item)
		{
			lock (_lockObj)
			{
				_full.WaitOne();
				_buffer.Enqueue(item);
				_empty.Release();
			}
		}

		public Item Take()
		{
			lock (_lockObj)
			{
				_empty.WaitOne();
				Item released = _buffer.Dequeue();
				_full.Release();
				return released;
			}
		}
	}
}
