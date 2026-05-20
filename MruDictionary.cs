// DecompilerFi decompiler from Assembly-CSharp.dll class: MruDictionary
using System.Collections.Generic;

public class MruDictionary<Key, Value>
{
	private int m_capacity;

	private LinkedList<KeyValuePair<Key, Value>> m_list;

	private Dictionary<Key, LinkedListNode<KeyValuePair<Key, Value>>> m_dict;

	public int Count => m_list.Count;

	public MruDictionary(int capacity)
	{
		m_capacity = capacity;
		m_list = new LinkedList<KeyValuePair<Key, Value>>();
		m_dict = new Dictionary<Key, LinkedListNode<KeyValuePair<Key, Value>>>(capacity);
	}

	public void Clear()
	{
		m_list.Clear();
		m_dict.Clear();
	}

	public void Add(Key key, Value value)
	{
		if (m_dict.TryGetValue(key, out LinkedListNode<KeyValuePair<Key, Value>> value2))
		{
			m_list.Remove(value2);
			m_list.AddFirst(value2);
			return;
		}
		if (m_dict.Count == m_capacity)
		{
			RemoveLast();
		}
		m_list.AddFirst(new KeyValuePair<Key, Value>(key, value));
		m_dict.Add(key, m_list.First);
	}

	public KeyValuePair<Key, Value> GetLast()
	{
		return m_list.Last.Value;
	}

	public void RemoveLast()
	{
		m_dict.Remove(m_list.Last.Value.Key);
		m_list.RemoveLast();
	}

	public bool TryGetValue(Key key, bool sort, out Value value)
	{
		if (m_dict.TryGetValue(key, out LinkedListNode<KeyValuePair<Key, Value>> value2))
		{
			if (sort)
			{
				m_list.Remove(value2);
				m_list.AddFirst(value2);
			}
			value = value2.Value.Value;
			return true;
		}
		value = default(Value);
		return false;
	}
}
