using bCabreraT1.Views;

namespace bCabreraT1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new vLogin()));
        }
    }
}