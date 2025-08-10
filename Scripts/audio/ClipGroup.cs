using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClipGroup : MonoBehaviour
{
	[SerializeField] private string groupName;
	[SerializeField] private AudioClip[] clips;
	
	public string GroupName => groupName;
	
	private RandomList<AudioClip> _randomList;
	
	private SoundManager _player;
	
	private void Awake()
	{
		_player = FindFirstObjectByType<SoundManager>();
		
		if(_player == null) throw new Exception("No GameMusicManager found");
	}

	public AudioClip GetNext()
	{
		_randomList ??= new RandomList<AudioClip>(clips);

		return _randomList.Next();
	}
}
