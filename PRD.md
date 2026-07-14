# PRD — BackupAT v1.0

## Produto
Aplicação Windows para backup automático de pastas com execução silenciosa em background e interface WPF pura.

## Persona
Usuários domésticos e profissionais que precisam manter cópias atualizadas de pastas locais sem intervenção manual.

## Requisitos Funcionais
- Copiar arquivos de **N pastas origem** para uma pasta destino recursivamente
- Cada pasta origem é espelhada em uma subpasta dentro do destino (ex: `D:\Backup\Documentos\...`)
- Sobrescrever arquivos existentes (espelhamento)
- Executar backup em intervalo configurável (minutos)
- Interface com log visual em tempo real
- Salvar/Carregar perfis de configuração (.json)
- Iniciar automaticamente com o Windows (registro HKCU\Run)
- Execução silenciosa em system tray
- Requer permissão de administrador

## Requisitos Não-Funcionais
- Leve: < 20 MB em disco
- Responsivo: não travar a UI durante cópia
- Silencioso: não mostrar janela ao iniciar com Windows (argumento --silent)
- Idioma: português do Brasil
- Codificação: UTF-8

## Critérios de Aceitação — v1.0
- [x] Usuário consegue adicionar/remover múltiplas pastas de origem
- [x] Backup executa no intervalo configurado automaticamente
- [x] Log exibe hora, arquivo e status de cada operação
- [x] Perfis JSON podem ser salvos e carregados
- [x] Ao marcar "Iniciar com Windows", o app aparece no registro HKCU\Run
- [x] Ícone na bandeja do sistema com menu de contexto
- [x] Execução como administrador (app.manifest)
- [x] Executável único autossuficiente (self-contained)
