# Status
Tarefa atual: M0-02
Concluídas: M0-01 (solução, pastas, global.json, .gitignore, LFS)
Bloqueios: Godot 4.8 .NET não está instalado na máquina de desenvolvimento; M0-02 em diante precisam do binário `godot` (definir variável GODOT para o check.sh).
APIs não verificadas: nenhuma ainda; validar na docs.godotengine.org/en/4.8/ a partir do M0-02.
Aguardando humano: instalar Godot 4.8 .NET (ou autorizar instalação via winget).
Decisões recentes: repositório em `rescaldo/`; spec salva em `docs/PLAN.md` (cópia de roadmap.md); global.json fixa 10.0.100 com rollForward latestFeature; .sln no formato clássico (--format sln) conforme seção 4.2.