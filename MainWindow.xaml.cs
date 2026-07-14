using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using BackupAT.Models;
using BackupAT.Services;
using Microsoft.Win32;

namespace BackupAT;

public partial class MainWindow : Window
{
    private readonly BackupService _backupService;
    private readonly ConfigService _configService;
    private readonly StartupService _startupService;
    private readonly ObservableCollection<string> _origens = new();
    private string? _configPath;

    public MainWindow(BackupService backupService, ConfigService configService)
    {
        InitializeComponent();

        _backupService = backupService;
        _configService = configService;
        _startupService = new StartupService();
        listBoxOrigens.ItemsSource = _origens;

        _backupService.OnArquivoProcessado += (completo, relativo, status) =>
        {
            var textoStatus = status switch
            {
                null => "Copiado",
                "Ignorado" => "Ignorado",
                _ => $"Erro: {status}"
            };
            Dispatcher.Invoke(() => AdicionarLog(relativo, textoStatus));
        };

        _backupService.OnLog += (mensagem) =>
            Dispatcher.Invoke(() => AdicionarLog("---", mensagem));

        chkIniciarComWindows.IsChecked = _startupService.EstaAtivo();

        var configPadrao = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "config.json");
        if (File.Exists(configPadrao))
        {
            CarregarConfig(configPadrao);
        }

        if (_configPath == null)
        {
            _configPath = configPadrao;
            SalvarConfigAtual();
        }
    }

    private void AdicionarLog(string arquivo, string status)
    {
        var entrada = new LogEntry
        {
            Hora = DateTime.Now.ToString("HH:mm:ss"),
            Arquivo = arquivo,
            Status = status
        };
        listViewLog.Items.Add(entrada);
        listViewLog.ScrollIntoView(entrada);
    }

    private void AdicionarOrigem(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog() == true)
        {
            var path = dialog.FolderName;
            if (!_origens.Contains(path))
                _origens.Add(path);
        }
    }

    private void RemoverOrigem(object sender, RoutedEventArgs e)
    {
        if (listBoxOrigens.SelectedItem is string item)
            _origens.Remove(item);
    }

    private void SelecionarDestino(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog() == true)
            txtDestino.Text = dialog.FolderName;
    }

    private void IniciarBackup(object sender, RoutedEventArgs e)
    {
        if (_backupService.Executando)
        {
            _backupService.Parar();
            btnIniciar.Content = "Iniciar";
            return;
        }

        if (_origens.Count == 0)
        {
            MessageBox.Show(this, "Adicione pelo menos uma pasta de origem.",
                "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var destino = txtDestino.Text.Trim();
        if (string.IsNullOrEmpty(destino))
        {
            MessageBox.Show(this, "Preencha a pasta de destino.",
                "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(txtIntervalo.Text.Trim(), out var intervaloMin) || intervaloMin < 1)
        {
            MessageBox.Show(this, "Intervalo deve ser um número maior que 0.",
                "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var origensList = _origens.ToList();
        _backupService.Iniciar(origensList, destino, intervaloMin * 60);
        btnIniciar.Content = "Executando...";
    }

    private void SalvarConfig(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Arquivo JSON (*.json)|*.json",
            DefaultExt = ".json",
            FileName = "config-backup.json"
        };

        if (dialog.ShowDialog() == true)
        {
            var config = new BackupConfig
            {
                PastasOrigem = _origens.ToList(),
                PastaDestino = txtDestino.Text.Trim(),
                IntervaloMinutos = int.TryParse(txtIntervalo.Text.Trim(), out var i) ? i : 1
            };
            _configService.Salvar(dialog.FileName, config);
            _configPath = dialog.FileName;
            AdicionarLog("---", $"Configuração salva: {dialog.FileName}");
        }
    }

    private void AbrirConfig(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "Arquivo JSON (*.json)|*.json",
            DefaultExt = ".json"
        };

        if (dialog.ShowDialog() == true)
        {
            CarregarConfig(dialog.FileName);
        }
    }

    private void CarregarConfig(string caminho)
    {
        var config = _configService.Carregar(caminho);
        if (config == null)
        {
            MessageBox.Show(this, "Não foi possível carregar o arquivo de configuração.",
                "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        _origens.Clear();
        foreach (var origem in config.PastasOrigem)
            _origens.Add(origem);

        txtDestino.Text = config.PastaDestino;
        txtIntervalo.Text = config.IntervaloMinutos.ToString();
        _configPath = caminho;
        AdicionarLog("---", $"Configuração carregada: {caminho}");
    }

    private void StartupChecked(object sender, RoutedEventArgs e)
    {
        _startupService.Ativar();
        AdicionarLog("---", "Iniciar com Windows ativado");
    }

    private void StartupUnchecked(object sender, RoutedEventArgs e)
    {
        _startupService.Desativar();
        AdicionarLog("---", "Iniciar com Windows desativado");
    }

    private void Sair(object sender, RoutedEventArgs e)
    {
        var resultado = MessageBox.Show(
            "A aplicação será fechada totalmente e não estará rodando no tray.\n\n" +
            "Para manter no tray, use o fechar da janela (X).",
            "Confirmar saída",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (resultado == MessageBoxResult.Yes)
            ((App)Application.Current).Sair();
    }

    private void SalvarConfigAtual()
    {
        var caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        var config = new BackupConfig
        {
            PastasOrigem = _origens.ToList(),
            PastaDestino = txtDestino.Text.Trim(),
            IntervaloMinutos = int.TryParse(txtIntervalo.Text.Trim(), out var i) ? i : 1
        };
        _configService.Salvar(caminho, config);
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        SalvarConfigAtual();
        e.Cancel = true;
        Hide();
    }
}
