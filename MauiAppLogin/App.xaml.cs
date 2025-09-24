
namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new Login();
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 700;

            return window;

        }

        internal class Current
        {
            public static Protegida MainPage { get; internal set; }

            public static implicit operator Current(Protegida v)
            {
                throw new NotImplementedException();
            }
        }
    } // Fecha Classe
} // Fecha NameSpace
