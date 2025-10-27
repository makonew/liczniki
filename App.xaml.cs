using Liczniki_MP22.ViewModels;

namespace Liczniki_MP22
{
    public partial class App : Application
    {
        public App(MainViewModel model)
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}