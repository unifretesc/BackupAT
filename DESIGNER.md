# DESIGNER — BackupAT v1.0

## Estilo
Interface WPF pura com aparência clássica do Windows. Sem dependências de terceiros para UI.

## Tipografia
- Títulos e labels: **Segoe UI Semibold**, 13–14px
- Corpo e inputs: Segoe UI, 13px
- Log (ListView): **Consolas** (monoespaçada), 12px

## Ícones
- Emoji unicode nativos: 📁 (pastas origem), 💾 (destino), ⏱ (intervalo)
- Botões de ação com texto simples

## Layout da Janela Principal

A janela (720×550) é dividida em 3 regiões verticais:

```
┌──────────────────────────────────────────────────────────┐
│  Região 1 — Configuração (topo)                          │
│  ┌──────────────────────────────────────────────────────┐│
│  │ 📁 Pastas Origem:                                    ││
│  │  ┌─────────────────────────┐  [Adicionar]            ││
│  │  │ C:\Users\Joao\Docs     │  [Remover]             ││
│  │  │ D:\Projetos\App        │                         ││
│  │  └─────────────────────────┘                         ││
│  │ 💾 Pasta Destino: [D:\Backup__________________] [...]││
│  │ ⏱ Intervalo (min): [1]            [   Iniciar    ]  ││
│  └──────────────────────────────────────────────────────┘│
│                                                          │
│  Região 2 — Log (centro, ocupa * espaço)                 │
│  ┌──────────────────────────────────────────────────────┐│
│  │ Hora     │  Arquivo                   │ Status       ││
│  ├──────────────────────────────────────────────────────┤│
│  │ 14:32:01 │  Docs/relatorio.pdf        │ Copiado      ││
│  │ 14:32:01 │  App/foto1.jpg             │ Ignorado     ││
│  │ 14:32:02 │  backup.zip                │ Erro: ...    ││
│  └──────────────────────────────────────────────────────┘│
│                                                          │
│  Região 3 — Ações (rodapé)                               │
│  ┌──────────────────────────────────────────────────────┐│
│  │ ☐ Iniciar com Windows                                ││
│  │ [Salvar Config...] [Abrir Config...] [Sair]          ││
│  └──────────────────────────────────────────────────────┘│
└──────────────────────────────────────────────────────────┘
```

## Ícone da Bandeja (System Tray)
- Ícone da aplicação: `Resources/icon.ico`
- Tooltip: "BackupAT — Clique duas vezes para abrir"

## Comportamento e UX

| Ação | Comportamento |
|---|---|
| Iniciar app sem argumentos | Abre janela principal |
| Iniciar app com `--silent` | Minimizado na bandeja (início automático) |
| Clicar no ícone da bandeja | Abre/foca janela principal |
| Duplo clique no ícone | Abre/foca janela principal |
| Fechar janela (X) | Oculta para bandeja (não encerra) |
| Menu de contexto > "Abrir BackupAT" | Abre janela |
| Menu de contexto > "Sair" | Encerra aplicação |
| Botão "Adicionar" | Abre diálogo de pasta e adiciona à lista |
| Botão "Remover" | Remove pasta selecionada da lista |
| Botão "Iniciar" | Inicia/para o ciclo de backup |
| Botão "Salvar Config..." | Abre diálogo Salvar como (.json) |
| Botão "Abrir Config..." | Abre diálogo Abrir (.json) |

## Estrutura no Destino
Cada pasta de origem vira uma subpasta com seu próprio nome dentro do destino:

```
D:\Backup\
├── Documentos\
│   ├── relatorio.pdf
│   └── fotos\
│       └── ferias.jpg
└── Projetos\
    ├── codigo.cs
    └── README.md
```

## Responsividade
- Janela redimensionável (mínimo 520×450)
- Colunas do ListView adaptáveis ao redimensionar
- Inputs expandem proporcionalmente
