# SPEC-DEV — BackupAT v1.0

## Stack

| Tecnologia | Versão | Motivo |
|---|---|---|
| C# | 12 | Moderno, tipado, nativo Windows |
| .NET | 8.0-windows | LTS, suporte WPF |
| WPF | — | Interface rica em XAML |
| Hardcodet.NotifyIcon.Wpf | 2.0.1 | Tray icon para WPF |
| System.Text.Json | nativo | Serialização JSON |

## Arquitetura
Código-behind + services. Sem ViewModel.

## Estrutura do Projeto

```
BackupAT/
├── App.xaml / App.xaml.cs          — Inicialização, tray icon, comandos globais
├── MainWindow.xaml / .xaml.cs      — Janela principal
├── app.manifest                    — requireAdministrator
├── Models/
│   └── BackupConfig.cs             — Dados serializáveis da configuração
├── Services/
│   ├── BackupService.cs            — Engine de cópia de arquivos
│   ├── ConfigService.cs            — Persistência JSON
│   └── StartupService.cs           — Registro no Windows (HKCU\Run)
└── Resources/
    └── icon.ico                    — Ícone da aplicação e bandeja
```

## Services

### BackupService
- `Iniciar(List<string> origens, string destino, int intervaloSegundos)` — inicia timer, processa N origens por ciclo
- `Parar()` — para o timer e libera recursos
- `bool Executando` — propriedade de estado
- `event Action<string, string, string?> OnArquivoProcessado` — (caminhoCompleto, caminhoRelativo, erro?)
- `event Action<string> OnLog` — mensagens gerais de log
- Para cada origem, cria subpasta com seu nome dentro do destino (`D:\Backup\NomePasta\...`)
- Cópia recursiva com `File.Copy(overwrite: true)`
- Ignora arquivos inalterados (compara LastWriteTimeUtc + Length)
- Tratamento de erros por arquivo (não interrompe o ciclo)

### ConfigService
- `BackupConfig? Carregar(string caminho)` — carrega JSON do disco
- `void Salvar(string caminho, BackupConfig config)` — salva JSON formatado

### StartupService
- `void Ativar()` — adiciona entrada em HKCU\Run
- `void Desativar()` — remove entrada de HKCU\Run
- `bool EstaAtivo()` — verifica se entrada existe

## Modelos

### BackupConfig
```json
{
  "pastas_origem": ["C:\\Users\\Joao\\Documentos", "D:\\Projetos"],
  "pasta_destino": "D:\\Backup",
  "intervalo_minutos": 5
}
```

## Tratamento de Erros
- Pastas sem permissão: registra log e continua
- Arquivos em uso por outro processo: registra log e continua
- Origem inexistente: registra log no início do ciclo e passa para a próxima
- Exceções não tratadas: capturadas no nível do ciclo, nunca quebram a aplicação

## Build e Publicação
```bash
# Restaurar dependências
dotnet restore

# Compilar
dotnet build

# Executar
dotnet run

# Publicar versão portátil em _dist_v2 (executável único com runtime embutido)
# Gera BackupAT.exe autossuficiente (~150 MB) que roda sem .NET instalado
dotnet publish -r win-x64 -p:PublishSingleFile=true -p:IncludeAllContentForSelfExtract=true --self-contained true -o _dist_v2/
```

## v1.0 — Entregue
- Interface WPF pura (sem MahApps, sem temas)
- Suporte a múltiplas pastas de origem com subpastas no destino
- Ícones emoji (📁💾⏱)
- Configuração via JSON (config.json)
- Execução em system tray
- Inicialização com Windows via registro
- Auto-salvamento da configuração ao fechar
- Argumento `--silent` para iniciar minimizado
