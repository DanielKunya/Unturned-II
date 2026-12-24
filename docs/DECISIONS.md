# Decisões

Ideias novas e mudanças de escopo vão para este arquivo, não para o código (seção 8 do plano).

| Data | Decisão | Motivo |
|---|---|---|
| 2026-12-24 | Pasta `src/Core/Logging/` criada para `ILogger`/`ConsoleLogger` (M0-06) | A lista de pastas do Core (plano 4.2) não prevê logging; é concern transversal, não cabe em Sim/Persistence/Net |
| 2026-12-24 | `SeededRandom` implementado sobre `System.Random` com semente | Mesma semente produz a mesma sequência; cliente e servidor rodam o mesmo .NET 10; nenhuma dependência externa (regras 0.2 e 3) |
| 2026-12-24 | `TuningLoader` valida e lança `InvalidDataException` com arquivo e campo | Regra de carregamento da seção 6.1 ("erro claro com arquivo e campo") aplicada a `data/tuning.json`; sem tipo de exceção próprio até precisar |