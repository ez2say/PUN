public interface IArtifactSyncManager
{
    void RegisterArtifact(Artifact artifact);
    void RegisterDestroyedArtifact(int artifactId);
}