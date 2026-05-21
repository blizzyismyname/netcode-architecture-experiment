using VContainer;

namespace Application
{
    public class AppContext
    {
        public static AppContext Instance;

        public readonly IObjectResolver ProjectContainer;

        public AppContext(IObjectResolver projectContainer)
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