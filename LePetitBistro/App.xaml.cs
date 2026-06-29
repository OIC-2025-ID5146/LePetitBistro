using System.Windows;
using LePetitBistro.Services;

namespace LePetitBistro;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var db = new DatabaseService();
        db.InitializeDatabase();

        base.OnStartup(e);
    }
}