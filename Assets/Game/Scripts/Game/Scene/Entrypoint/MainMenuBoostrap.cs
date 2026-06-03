using Project;
using Game.Factories;
using UnityEngine;
using VContainer;

namespace Game.Scene
{
    public abstract class MainMenuBootstrap : SceneBootstrap
    {
        [SerializeField] private UiPrefabsConfig _config;

        protected override void Awake()
        {
            ProjectContext.Instance.ProjectContainer.Inject(this);

            var sceneContainer = SetupSceneContainer(_container);
            SetupSceneContext(sceneContainer);
        }

        protected override IScopedObjectResolver SetupSceneContainer(IObjectResolver projectContainer)
        {
            IScopedObjectResolver sceneContainer = projectContainer.CreateScope(builder =>
            {
                RegisterFactories(builder);
            });

            return sceneContainer;
        }

        private void RegisterFactories(IContainerBuilder builder)
        {
            builder.Register(
                resolver => new MainMenuFactory(resolver, _config.MainMenuPrefab), 
                Lifetime.Singleton);
        }
    }
}