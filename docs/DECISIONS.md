# Decisões

Ideias novas e mudanças de escopo vão para este arquivo, não para o código (seção 8 do plano).

| Data | Decisão | Motivo |
|---|---|---|
| 2026-12-24 | Pasta `src/Core/Logging/` criada para `ILogger`/`ConsoleLogger` (M0-06) | A lista de pastas do Core (plano 4.2) não prevê logging; é concern transversal, não cabe em Sim/Persistence/Net |
| 2026-12-24 | `SeededRandom` implementado sobre `System.Random` com semente | Mesma semente produz a mesma sequência; cliente e servidor rodam o mesmo .NET 10; nenhuma dependência externa (regras 0.2 e 3) |
| 2026-12-24 | `TuningLoader` valida e lança `InvalidDataException` com arquivo e campo | Regra de carregamento da seção 6.1 ("erro claro com arquivo e campo") aplicada a `data/tuning.json`; sem tipo de exceção próprio até precisar |
| 2026-12-24 | `IWorldQuery` e tipos de consulta (`CapsuleShape`, `MoveResult`, `RayHit`, `RayMask`) em `src/Core/Sim/` (M1-01) | A lista de pastas do Core (plano 4.2) não tem pasta Physics; `Movement.Step` (Sim) consome `IWorldQuery` |
| 2026-12-24 | `MoveCapsule` faz varredura única sem slide; slide/projeção fica no `Movement.Step` (M1-02) | O plano separa consulta de mundo (Core) do passo de movimento; o adaptador real (M1-04, `PhysicsServer3D.BodyTestMotion`) implementa a mesma interface |
| 2026-12-24 | `RayMask` com apenas `None`/`World` por ora (M1-01) | YAGNI; camadas de entidade (balística, IA) entram quando precisarem |
| 2026-12-24 | `Movement.Step(state, cmd, world, tuning)` recebe `Tuning` como quarto parâmetro (M1-02) | O esboço da seção 5.4 mostra três argumentos; velocidades/cápsula são números de jogo e ficam em `data/tuning.json` (regra 0.2); servidor e cliente compartilham o mesmo passo com o mesmo tuning |
| 2026-12-24 | Stamina adiada (M1-02) | O pronto-quando de M1-02 são as velocidades da seção 6.3; correr sem stamina vale até a tarefa que a exigir (M1-05/M3) |
| 2026-12-24 | FakeWorld trata a cápsula como ponto a `radius` acima dos pés; altura de stance verificada via `LastShape` (M1-02) | O fake testa a lógica do `Movement.Step`; colisão real cápsula-caixa chega no adaptador M1-04 (`PhysicsServer3D.BodyTestMotion`) |