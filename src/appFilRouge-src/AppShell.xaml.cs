///ETML
///Author      : Kentin Fankhauser
///Date        : 04.11.2026
///Description : Shell of the application: registers the navigation routes of the pages

namespace appFilRouge
{
    /// <summary>
    /// Main Shell of the application (tab bar defined in AppShell.xaml).
    /// Registers the routes used by Shell.Current.GoToAsync to open the pages.
    /// </summary>
    public partial class AppShell : Shell
    {
        /// <summary>
        /// Creates the Shell and registers a route for each page that can be opened by navigation
        /// </summary>
        public AppShell()
        {
            InitializeComponent();

            //Ingredient pages: library and creation/edition form
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("NewIngredient", typeof(NewIngredient));
            //Meal pages: meal list and creation form ("+" button of the Meals page)
            Routing.RegisterRoute("Meals", typeof(Meals));
            Routing.RegisterRoute("NewMeal", typeof(NewMeal));
            Routing.RegisterRoute("DetailMeal", typeof(DetailMeal));
        }
    }
}