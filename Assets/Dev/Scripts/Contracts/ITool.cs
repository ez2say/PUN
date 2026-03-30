public interface ITool
{
    bool IsActive { get; }
    void SetActive(bool active);
}