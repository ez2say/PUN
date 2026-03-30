using UnityEngine;
using UnityEngine.UI;
using Zenject;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text collectedText;

    [Inject] private IGameStateManager _gameStateManager;

    private void Start()
    {
        _gameStateManager.OnArtifactCollected += UpdateUI;
        UpdateUI(_gameStateManager.CollectedArtifacts, _gameStateManager.TotalArtifacts);
    }

    private void UpdateUI(int collected, int total) => collectedText.text = $"Collected: {collected}/{total}";

    private void OnDestroy() => _gameStateManager.OnArtifactCollected -= UpdateUI;
}