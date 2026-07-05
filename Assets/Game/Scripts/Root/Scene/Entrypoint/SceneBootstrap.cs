using UnityEngine;
using VContainer;
using Root.Project;

namespace Root.Scene.Entrypoint
{
    public abstract class SceneBootstrap : MonoBehaviour
    {
        [Inject] protected IObjectResolver _container;

        [SerializeField] protected Transform _systemsParent;

        protected virtual void Awake()
        {
            ProjectContext.Instance.ProjectContainer.Inject(this);

            var sceneContainer = SetupSceneContainer(_container);
            SetupSceneContext(sceneContainer);
        }

        protected virtual IScopedObjectResolver SetupSceneContainer(IObjectResolver projectContainer)
        {
            IScopedObjectResolver sceneContainer = projectContainer.CreateScope();

            return sceneContainer;
        }

        protected SceneContext SetupSceneContext(IScopedObjectResolver sceneContainer)
        {
            var sceneContext = new GameObject("SceneContext");

            sceneContext.transform.parent = _systemsParent;

            var component = sceneContext.AddComponent<SceneContext>();

            component.Construct(sceneContainer);

            return component;
        }
    }
}
