using System;

public class GameStateManager : IGameStateManager
{
    private int _collectedArtifacts;
    private int _totalArtifacts;

    public int CollectedArtifacts => _collectedArtifacts;
    public int TotalArtifacts => _totalArtifacts;

    public event Action<int, int> OnArtifactCollected;
    public event Action OnGameCompleted;

    public GameStateManager(int totalArtifacts)
    {
        _totalArtifacts = totalArtifacts;
        _collectedArtifacts = 0;
    }

    public void CollectArtifact()
    {
        if (_collectedArtifacts >= _totalArtifacts) return;

        _collectedArtifacts++;
        OnArtifactCollected?.Invoke(_collectedArtifacts, _totalArtifacts);

        if (_collectedArtifacts == _totalArtifacts)
        {
            OnGameCompleted?.Invoke();
        }
    }

    public void SetCollected(int collected)
    {
        _collectedArtifacts = collected;
        OnArtifactCollected?.Invoke(_collectedArtifacts, _totalArtifacts);

        if (_collectedArtifacts >= _totalArtifacts)
        {
            OnGameCompleted?.Invoke();
        }
    }

    public void ResetGame()
    {
        _collectedArtifacts = 0;
        OnArtifactCollected?.Invoke(_collectedArtifacts, _totalArtifacts);
    }
}