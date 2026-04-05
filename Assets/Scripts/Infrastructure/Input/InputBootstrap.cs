namespace Infrastructure.Input
{
    public class InputBootstrap
    {
        public PlayerInput Initialize()
        {
            var inputActions = new InputActions();

            var playerInput = new PlayerInput(inputActions);
            playerInput.Initialize();

            return playerInput;
        }
    }
}
