# AGENTS — BackupAT v1.0

## Contexto
Aplicação Windows WPF .NET 8 para backup automático de pastas com interface gráfica e execução em system tray.

## Stack
- C# 12 / .NET 8.0-windows
- WPF (XAML)
- Hardcodet.NotifyIcon.Wpf 2.0.1
- System.Text.Json (nativo)

## Propósito
Este arquivo instrui agentes de IA que auxiliam no desenvolvimento deste projeto.

## Regras para Agentes

1. **Sem comentários no código** — não adicionar comentários a menos que estritamente necessário
2. **Idioma** — todo código, strings e interface do usuário em **português do Brasil**
   - Exceção: nomes de métodos herdados do .NET (OnStartup, OnClick, etc.)
3. **UTF-8** — todos os arquivos devem estar codificados em UTF-8
4. **Não modificar documentação** — não alterar PRD.md, SPEC-DEV.md, DESIGNER.md ou AGENTS.md sem permissão explícita
5. **UI Thread** — usar `Dispatcher.Invoke` para atualizar a UI a partir de threads secundárias
6. **Tratamento de erros** — capturar exceções silenciosamente e registrar no log; nunca travar a aplicação
7. **Services** — verificar se a funcionalidade já existe em Services/ antes de duplicar
8. **Simplicidade** — código-behind é aceitável; ViewModel não é obrigatório

## Comandos

```bash
# Restaurar pacotes
dotnet restore

# Compilar
dotnet build

# Executar
dotnet run

# Publicar versão portátil em _dist_v2 (executável único com runtime embutido)
# Gera BackupAT.exe autossuficiente (~150 MB) que roda sem .NET instalado
dotnet publish -r win-x64 -p:PublishSingleFile=true -p:IncludeAllContentForSelfExtract=true --self-contained true -o _dist_v2/
```

## Estrutura de Diretórios

```
BackupAT/
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── app.manifest
├── Models/
│   └── BackupConfig.cs
├── Services/
│   ├── BackupService.cs
│   ├── ConfigService.cs
│   └── StartupService.cs
└── Resources/
    └── icon.ico
```

## v1.0 — Finalizada
Interface WPF pura, sem dependências de UI de terceiros.
