
using FINAL_PROJECT_GLAM.Services;

namespace FINAL_PROJECT_GLAM
{
    public partial class App : Application
    {
        private readonly DatabaseService databaseService;

        public App(DatabaseService databaseService)
        {
            InitializeComponent();

            this.databaseService = databaseService;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            window.Created += async (sender, e) =>
            {
                try
                {
                    await databaseService.InitAsync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Database error: " + ex.Message);
                }
            };

            return window;
        }
    }
}
