using System.Windows;
using System.Windows.Media.Imaging;
using Hardcodet.Wpf.TaskbarNotification;
using BackupAT.Services;

namespace BackupAT;

public partial class App : Application
{
    private TaskbarIcon? _trayIcon;
    private MainWindow? _mainWindow;
    private readonly BackupService _backupService = new();
    private readonly ConfigService _configService = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _trayIcon = new TaskbarIcon
        {
            IconSource = BitmapFrame.Create(
                new Uri("pack://application:,,,/Resources/icon.ico")),
            ToolTipText = "BackupAT — Clique duas vezes para abrir"
        };

        _trayIcon.TrayMouseDoubleClick += (_, _) => AbrirJanela();

        var menu = new System.Windows.Controls.ContextMenu();
        var itemAbrir = new System.Windows.Controls.MenuItem { Header = "Abrir BackupAT" };
        itemAbrir.Click += (_, _) => AbrirJanela();
        var itemSair = new System.Windows.Controls.MenuItem { Header = "Sair" };
        itemSair.Click += (_, _) => Sair();
        menu.Items.Add(itemAbrir);
        menu.Items.Add(itemSair);
        _trayIcon.ContextMenu = menu;

        if (!e.Args.Contains("--silent"))
        {
            AbrirJanela();
        }
    }

    internal void AbrirJanela()
    {
        if (_mainWindow == null)
        {
            _mainWindow = new MainWindow(_backupService, _configService);
            _mainWindow.Closed += (_, _) => _mainWindow = null;
        }

        _mainWindow.Show();
        if (_mainWindow.WindowState == WindowState.Minimized)
            _mainWindow.WindowState = WindowState.Normal;
        _mainWindow.Activate();
    }

    internal void Sair()
    {
        _backupService.Parar();
        _trayIcon?.Dispose();
        Shutdown();
    }
}
