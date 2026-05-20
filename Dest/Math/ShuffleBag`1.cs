// DecompilerFi decompiler from Assembly-CSharp.dll class: Dest.Math.ShuffleBag`1
using System.Collections;
using System.Collections.Generic;

namespace Dest.Math
{
	public class ShuffleBag<T> : IEnumerable, IEnumerable<T>
	{
		private Rand _rand;

		private List<T> _items;

		private int _index;

		public int Count => _items.Count;

		public ShuffleBag()
		{
			_rand = Rand.Instance;
			_items = new List<T>();
		}

		public ShuffleBag(int capacity)
		{
			_rand = Rand.Instance;
			_items = new List<T>(capacity);
		}

		public ShuffleBag(Rand rand)
		{
			_rand = rand;
			_items = new List<T>();
		}

		public ShuffleBag(Rand rand, int capacity)
		{
			_rand = rand;
			_items = new List<T>(capacity);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(T item, uint count = 1)
		{
			for (uint num = 0u; num < count; num++)
			{
				_items.Add(item);
			}
			_index = _items.Count - 1;
		}

		public T NextItem()
		{
			if (_index < 1)
			{
				_index = _items.Count - 1;
				return _items[0];
			}
			int index = _rand.NextInt(_index + 1);
			T val = _items[index];
			_items[index] = _items[_index];
			_items[_index] = val;
			_index--;
			return val;
		}

		public void Reset()
		{
			_index = _items.Count - 1;
		}

		public void Clear()
		{
			_items.Clear();
			_index = 0;
		}

		public IEnumerator<T> GetEnumerator()
		{
			int i = 0;
			for (int len = _items.Count; i < len; i++)
			{
				yield return NextItem();
			}
		}
	}
}
