using System;

public interface IGameStateManager
{
    int CollectedArtifacts { get; }
    int TotalArtifacts { get; }

    event Action<int, int> OnArtifactCollected;
    event Action OnGameCompleted;

    void CollectArtifact();
    void ResetGame();
    void SetCollected(int collected);
}