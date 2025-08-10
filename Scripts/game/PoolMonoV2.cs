using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class PoolMonoV2<T> where T : MonoBehaviour
{
	private Action<T> onCreated = null;
	private Action<T> onTake = null;
	
	private readonly T prefab;
	public bool autoExpand { get; set; }
	private Transform container;
	private List<T> pool;

	public List<T> PoolItems => pool;

	public T[] GetItems()
	{
		return pool.ToArray();
	}
	
	public PoolMonoV2(T prefab, int count)
	{
		this.prefab = prefab;
		this.container = null;

		CreatePool(count);
	}

	public PoolMonoV2(T prefab, int count, Transform container)
	{
		this.prefab = prefab;
		this.container = container;
		CreatePool(count);
	}

	public PoolMonoV2(T prefab, int count, Action<T> onCreated = null, Action<T> onTake = null)
	{
		this.prefab = prefab;
		this.onCreated = onCreated;
		this.onTake = onTake;
		CreatePool(count);
	}

	public IEnumerator ForEachRoutine(Func<T, IEnumerator> action)
	{
		foreach (var item in pool)
		{
			yield return action(item);
		}
	} 
		
	public void HideAll()
	{
		pool.ForEach(x => x.gameObject.SetActive(false));

		foreach (var p in pool)
		{
			if (p.gameObject.activeInHierarchy) p.gameObject.SetActive(false);
		}
	}
	
	private void CreatePool(int count)
	{
		this.pool = new List<T>();

		for(var i = 0; i < count; i++)
			this.CreateObject();
	}
	
	private T CreateObject(bool isActiveByDefault = false)
	{
		var createdObject = Object.Instantiate(this.prefab, this.container);
		onCreated?.Invoke(createdObject);
		createdObject.gameObject.SetActive(isActiveByDefault);
		this.pool.Add(createdObject);
		
		return createdObject;
	}

	private bool HasFreeElement(out T element)
	{
		int count = pool.Count;
		if (count == 0)
		{
			element = null;
			return false;
		}

		// Создаем список индексов
		int[] indices = new int[count];
		for (int i = 0; i < count; i++)
			indices[i] = i;

		// Перемешиваем индексы (Fisher-Yates Shuffle)
		for (int i = count - 1; i > 0; i--)
		{
			int j = UnityEngine.Random.Range(0, i + 1);
			(indices[i], indices[j]) = (indices[j], indices[i]); // swap
		}

		// Перебираем в случайном порядке
		for (int i = 0; i < count; i++)
		{
			var t = pool[indices[i]];
			if (!t.gameObject.activeInHierarchy)
			{
				element = t;
				element.gameObject.SetActive(true);
				onTake?.Invoke(element);
				return true;
			}
		}

		element = null;
		return false;
	}

	public T GetFreeElement()
	{
		if(this.HasFreeElement(out var element))
			return element;

		if (this.autoExpand)
		{
			var newObj = this.CreateObject(true);
			return newObj;
		}

		throw new System.Exception($"There is no object of type {typeof(T)}");
	}
}
