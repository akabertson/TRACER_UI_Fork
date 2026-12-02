namespace tracer
{
    //! Everything a view may get from outside. Extended only via the architect.
    public sealed class MenuViewDependencies
    {
        public UIManager UiManager { get; }

        public MenuViewDependencies(UIManager uiManager)
        {
            UiManager = uiManager;
        }
    }
}
