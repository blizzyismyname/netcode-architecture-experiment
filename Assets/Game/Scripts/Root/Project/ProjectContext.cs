using VContainer;

namespace Root.Project
{
    public class ProjectContext
    {
        public static ProjectContext Instance;

        public readonly IObjectResolver ProjectContainer;

        public ProjectContext(IObjectResolver projectContainer)
        {
            ProjectContainer = projectContainer;
        }

        public void Initialize()
        {
            if (Instance != null)
                return;

            Instance = this;
        }
    }
}