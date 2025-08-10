using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LevelGenerator : MonoBehaviour
{
    private bool _built = false;

    public IEnumerator Build()
    {
        if (_built) yield break;

        yield return OnBuild();
        
        _built = true;
    }

    public void StartGame()
    {
        if (!_built)
            throw new InvalidOperationException("Build must be called before StartGame.");
        
        OnStartGame();
    }

    public abstract void StopGame();
    protected abstract void OnStartGame();
    protected abstract IEnumerator OnBuild();

    public event Action<int> OnLevelChanged;
    protected void RaiseLevelChanged(int level) => OnLevelChanged?.Invoke(level);
}
