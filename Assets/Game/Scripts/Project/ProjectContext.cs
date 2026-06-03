using VContainer;

namespace Project
{
<<<<<<<< HEAD:Assets/Game/Scripts/Project/AppContext.cs
    public class AppContext
    {
        public static AppContext Instance;

        public readonly IObjectResolver ProjectContainer;

        public AppContext(IObjectResolver projectContainer)
========
    public class ProjectContext
    {
        public static ProjectContext Instance;

        public readonly IObjectResolver ProjectContainer;

        public ProjectContext(IObjectResolver projectContainer)
>>>>>>>> main:Assets/Game/Scripts/Project/ProjectContext.cs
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