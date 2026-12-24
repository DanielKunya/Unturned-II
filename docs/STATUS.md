# Status
Tarefa atual: M0-03
Concluídas: M0-01 (solução, pastas, global.json, .gitignore, LFS); M0-02 (projeto Godot C# referenciando o Core; --headless --quit sai com 0)
Bloqueios: nenhum. Godot 4.8 .NET instalado em D:\Unturned\godot (zip oficial 4.8-stable; winget falhou por contexto elevado) e GODOT definido no escopo de usuário.
APIs não verificadas: nenhuma pendente. Verificadas em docs 4.8: dotnet/project/solution_directory (diretório do .sln) e Godot.NET.Sdk 4.8.0 no NuGet; alvo net10.0 compila com o SDK.
Aguardando humano: repositório fornecido (https://github.com/DanielKunya/Unturned-II.git); falta push e verificação do CI verde.
Decisões recentes: cena raiz mínima game/Scenes/Root.tscn como main_scene (seção 7 permite .tscn simples como raiz); Rescaldo.csproj com EnableDynamicLoading e ProjectReference ao Core; Godot instalado fora do repositório.