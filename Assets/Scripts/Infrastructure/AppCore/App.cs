using VContainer;

namespace Infrastructure.App
{
    public class App
    {
        public static App Instance;

        public readonly IObjectResolver ProjectContainer;

        public App(IObjectResolver projectContainer)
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