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