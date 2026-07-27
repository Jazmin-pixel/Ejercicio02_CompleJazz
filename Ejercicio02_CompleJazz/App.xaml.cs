using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio02_CompleJazz
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new suma());
        }
    }
}