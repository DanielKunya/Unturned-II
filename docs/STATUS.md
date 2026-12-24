# Status
Tarefa atual: M0-05
Concluídas: M0-01 (solução, pastas, global.json, .gitignore, LFS); M0-02 (projeto Godot C# referenciando o Core; --headless --quit sai com 0); M0-03 (tools/check.sh e CI; CI verde no commit vazio 664ceac; remote origin = https://github.com/DanielKunya/Unturned-II.git); M0-04 (ArchitectureTests: falha se o Core referenciar Godot; verificado em vermelho com sonda temporária GodotSharp e revertida)
Bloqueios: nenhum.
APIs não verificadas: nenhuma pendente. Verificadas em docs 4.8: dotnet/project/solution_directory (diretório do .sln) e Godot.NET.Sdk 4.8.0 no NuGet; alvo net10.0 compila com o SDK.
Aguardando humano: nada; M0-05 (Boot com --server/--client/--scenario) é código puro.
Decisões recentes: ArchitectureTests lê as referências de assembly de Core.dll via Assembly.LoadFrom (o compilador descarta referências não usadas, então a sonda de verificação precisava usar um tipo Godot de verdade); check.sh contém só as linhas das partes existentes (a linha --scenario=all entra no M0-05); *.sh fixado em LF no .gitattributes; cena raiz mínima game/Scenes/Root.tscn como main_scene; repositório público em github.com/DanielKunya/Unturned-II.