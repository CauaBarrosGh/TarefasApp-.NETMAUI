// Local: AppShell.xaml.cs

using TarefasApp.Views;

namespace TarefasApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Registra todas as páginas para a navegação Shell
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(DetalhePage), typeof(DetalhePage));
            Routing.RegisterRoute(nameof(AdicionarTarefaPage), typeof(AdicionarTarefaPage));
            Routing.RegisterRoute(nameof(EditarTarefaPage), typeof(EditarTarefaPage));
        }
    }
}