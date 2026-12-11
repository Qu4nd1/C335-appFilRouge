namespace appFilRouge
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("NewIngredient", typeof(NewIngredient));
            Routing.RegisterRoute("Meals", typeof(Meals));
            Routing.RegisterRoute("NewMeal", typeof(NewMeal));
        }
    }
}
