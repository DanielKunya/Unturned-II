# RESCALDO: arquitetura e roadmap

Jogo de sobrevivência multiplayer **original**, inspirado nas ideias publicadas sobre o Unturned II (4.0).
"Rescaldo" é nome provisório. Data deste plano: 21/12/2026.

---

## 0. Instruções para o modelo programador (leia antes de tudo)

Você é o programador deste projeto. Este arquivo é a especificação. Salve-o em `docs/PLAN.md`.

### 0.1 Ciclo de trabalho (uma tarefa por sessão)

1. Leia a seção 0, a seção 3, `docs/STATUS.md` e a tarefa atual no roadmap (seção 9). Leia das outras seções só o que a tarefa citar.
2. Pegue a **primeira tarefa não concluída**. Não pule marcos.
3. Escreva primeiro o teste que prova o critério "Pronto quando".
4. Implemente o mínimo para o teste passar.
5. Rode `./tools/check.sh`. Ele precisa terminar com código 0.
6. Atualize `docs/STATUS.md` (modelo no apêndice A).
7. Faça um commit: `M2-03: predição e reconciliação do movimento`.

### 0.2 Regras fixas

- **Não invente API.** Seus dados de treino podem ser anteriores ao Godot 4.8. Na dúvida, confira em https://docs.godotengine.org/en/4.8/ ou compile um exemplo mínimo. Se não puder conferir, escreva isso no STATUS.
- `src/Core` **nunca** referencia Godot. O teste `ArchitectureTests` garante isso.
- O servidor é a autoridade. O cliente envia intenções, nunca resultados.
- Não use `MultiplayerSynchronizer`, `MultiplayerSpawner` nem `[Rpc]`. A rede é o protocolo da seção 5.
- Números de jogo ficam em `data/*.json`, nunca fixos no código.
- Nunca apague nem desabilite um teste para o build passar.
- Não adicione dependência que não esteja na seção 3. Se precisar, pare e pergunte.
- Arquivos com no máximo ~300 linhas. Uma classe pública por arquivo.
- Identificadores e comentários em inglês. Documentação em português.
- Depois de 3 tentativas falhas no mesmo erro, **pare** e registre o bloqueio no STATUS.
- Tarefas marcadas com **[HUMANO]** dependem de alguém olhar ou jogar. Entregue, escreva o roteiro de teste e espere.

### 0.3 Propriedade intelectual (obrigatório)

- Não use código, modelos, texturas, sons, mapas, nomes ou lore do Unturned.
- O código do Unturned 3 (`SmartlyDressedGames/U3-SDK`) é público, mas sob licença **não comercial**. Não abra, não copie, não "traduza".
- Não use "Unturned", "Turned", "Eaglefire", "Pineridge" nem outros nomes deles no jogo.
- Assets: só próprios ou CC0 (Kenney, Quaternius, Poly Haven, ambientCG). Registre cada um em `docs/ASSETS.md` com origem e licença.

---

## 1. O que se sabe sobre o Unturned II

Síntese de fontes públicas (lista no fim). Não é leitura de todos os devlogs.
É **referência de design**. O que vamos construir está na seção 2 em diante.

### 1.1 Situação

- Continuação do Unturned feita pela Smartly Dressed Games (Nelson Sexton), em Unreal Engine 4, planejada como gratuita.
- Devlogs a partir de 2017. Primeira demo fechada (veículos) em outubro de 2018; o acesso foi ampliado depois.
- **Pausado por tempo indeterminado em 11/05/2022.** Em 2023 o autor falou publicamente sobre questões pessoais e de saúde mental ligadas ao período.
- Parte das ideias foi levada para o Unturned 3 (por exemplo, o Housing Planner).
- Em julho de 2026 o código do Unturned 3 foi publicado sob licença não comercial.
- Não encontrei anúncio de retomada.

### 1.2 O que chegou a existir na beta privada

| Sistema | O que havia |
|---|---|
| Veículos | Hatchback de 4 lugares, chave, ignição, setas, faróis alto e baixo, vidros que abrem e quebram, áudio diferente com vidros fechados |
| Física de entidades | Ficar em pé sobre veículo em movimento herdando a velocidade |
| Inventário | Reescrito com itens compostos por componentes, em vez de herança |
| Armas | Arma desmontável até o receptor; peças modulares (cano, guarda-mão, coronha) e acessórios por tipo de trilho |
| Munição | Sistema de calibres, carregadores preenchidos bala a bala, pilhas divisíveis |
| Corpo a corpo | Acerto por contato físico durante o golpe, podendo atingir vários alvos; socos tratados como arma |
| Empunhadura | Uma ou duas mãos, canhoto/destro, duas armas ao mesmo tempo |
| Armadura | Só protege com placas instaladas; cada placa tem durabilidade |
| Peso | Todo item pesa; excesso reduz a velocidade (limite suave) |
| Roupas | Vários slots, bolsos modulares, camuflagem ghillie que acompanha a estação |
| Rede | Servidor confirma acertos antes dos efeitos; fila de comandos de inventário no cliente; Replication Graph da Unreal |
| Interação | Acessar inventário de jogador ou cadáver; itens guardados visíveis em coldres; chaves e códigos para loot |
| Modos | Horda (ondas), mapa de combate próximo, campo de tiro |
| Zumbificação | Experimental: o jogador vira um zumbi que sai andando com o equipamento |

### 1.3 O que era plano ou ideia (nunca garantido)

- **Base:** ferramenta única de construção; portas, trancas e aríete; energia com fios; canos e esteiras; torretas alimentadas; móveis.
- **Crafting:** mais profundo, com máquinas e fila de produção.
- **Combate:** munição em níveis contra armadura, seletor de tiro, padrões de recuo, zeragem de mira, coronhada, bloqueio, capacete arrancado, estado caído com reanimação.
- **Sobrevivência:** nutrição, consumo em porções, caça com esfola, agricultura com irrigação, fogo que se espalha.
- **Mundo:** biomas, estações, clima (chuva, neve, neblina, raios), noite conforme a fase da lua, dormir.
- **Movimento:** deslizar, rolar, escalar, pendurar, mergulhar.
- **Veículos:** bicicleta, 4x4, motorhome com interior, submarino, ligação direta, pneus trocáveis, porta-malas visível.
- **Inimigos:** mutantes de aparência orgânica, focos de crescimento em prédios, tipos especiais, bandidos com cobertura, NPCs com rotina e missões.
- **Excursões:** entrar numa realidade paralela, saquear e sair rápido.
- **Outros:** habilidades ganhas pela prática, história com finais, replays, mods, servidores oficiais com progresso compartilhado.

### 1.4 Lição para este projeto

A lista acima é enorme para uma equipe minúscula. Aqui a ordem é: **um pedaço jogável em rede primeiro, profundidade depois**.

---

## 2. Visão e escopo do Rescaldo

**Frase do jogo:** sobreviver numa região abandonada, saqueando, montando equipamento peça por peça e erguendo abrigo, sozinho ou em grupo, contra infectados chamados **Ocos**.

**Pilares:** (1) equipamento modular e legível; (2) inventário físico com peso; (3) base que importa; (4) multiplayer autoritativo desde o primeiro dia.

**Estilo visual:** low-poly, cores chapadas, sem texturas detalhadas.

### 2.1 Versão 0.1 (o alvo deste roadmap)

- 1 mapa feito à mão, 1 x 1 km.
- Até 16 jogadores em servidor dedicado; single-player = servidor local no mesmo processo.
- Andar, correr, agachar, pular. Primeira pessoa.
- Inventário em grade, roupas com bolsos, peso.
- 1 fuzil, 1 pistola, 1 arma corpo a corpo, com 3 tipos de acessório.
- Vida, fome, sede, stamina, sangramento.
- Ocos com visão e audição.
- Coleta, crafting com fila, construção com 8 peças e porta com código.
- 1 carro.
- Persistência do servidor, ciclo dia e noite.

### 2.2 Fora da 0.1

Estações, clima, fogo, eletricidade, canos, esteiras, agricultura, NPCs, missões, excursões, barcos, aviões, mods, Steam, anticheat de terceiros, console e mobile.

---

## 3. Stack

| Área | Escolha | Motivo |
|---|---|---|
| Engine | **Godot 4.8 (versão .NET)**, renderer Forward+ | Código aberto, cenas em texto, roda headless |
| Linguagem | **C# 14 / .NET 10** (`Nullable` ligado, avisos como erro) | O compilador pega erros do modelo cedo |
| Testes | xUnit para o Core; cenários headless no Godot para integração | Verificáveis sem tela |
| Física | Jolt (integrada ao Godot) | Padrão atual para 3D |
| Transporte | ENet (`ENetConnection` do Godot), atrás de `ITransport` | UDP com canais confiáveis e não confiáveis |
| Dados | JSON + validação própria no carregamento | Fácil de ler e de gerar |
| Persistência | SQLite (`Microsoft.Data.Sqlite`), só no servidor | Transacional, um arquivo |
| Modelos 3D | Blender, exportando glTF (`.glb`) | Formato aberto |
| Versionamento | Git + Git LFS (`.glb`, `.png`, `.ogg`, `.wav`) | |
| CI | GitHub Actions rodando `tools/check.sh` | |

**Por que não Unreal:** Blueprints e assets binários são ilegíveis para um modelo que só lê texto. **Unity** serviria, mas depende mais do editor. **Não use GDScript** neste projeto.

**Fixe as versões** em `global.json` e no `.csproj`. Não atualize a engine no meio de um marco.

**Atenção no 4.8:** exige .NET 10, e consultas do `PhysicsDirectSpaceState3D` passaram a retornar objetos tipados em vez de dicionários. Exemplos antigos da internet podem não compilar.

---

## 4. Arquitetura

### 4.1 Camadas

```
Client (Godot)          Server (Godot, headless)
  input, câmera, UI,      mundo físico, IA,
  interpolação, efeitos   regras, persistência
        \                   /
         Core (C# puro: regras, estado, protocolo)
```

Dependências só apontam para baixo. Client e Server não se referenciam.

### 4.2 Pastas

```
rescaldo/
  global.json
  Rescaldo.sln
  docs/        PLAN.md STATUS.md ASSETS.md DECISIONS.md
  data/        items/ recipes/ loot/ enemies/ tuning.json
  src/Core/    Math/ Items/ Inventory/ Combat/ Survival/ Crafting/
               Building/ AI/ Net/ Sim/ Persistence/
  tests/Core.Tests/
  game/        project.godot Rescaldo.csproj
    Boot/      escolhe cliente, servidor ou teste
    Shared/    adaptadores Godot (física, transporte)
    Server/    Client/    Scenes/    Assets/    Scenarios/
  tools/       check.sh run-server.sh run-client.sh
```

No .NET 10, `dotnet new sln` cria `.slnx` por padrão: use `dotnet new sln --format sln`, e em `project.godot` aponte `dotnet/project/solution_directory` para `..`.

`game/Rescaldo.csproj` usa `Godot.NET.Sdk/4.8.0`, `net10.0` e referencia `../src/Core/Core.csproj`.
`data/` é copiada para o build exportado por um passo do `tools/`, pois fica fora de `res://`.

### 4.3 Simulação

- Tick fixo de **30 Hz** no servidor e na predição do cliente. Renderização livre, com interpolação.
- Tempo de jogo é `uint Tick`. Nada de `DateTime.Now` nas regras.
- Aleatoriedade por `IRandom` com semente, injetado.
- Entidades: `EntityId` (uint, nunca reutilizado na mesma execução) + dados em classes simples no Core. Sem framework ECS.

Ordem do tick no servidor:
1. Ler rede e validar. 2. Aplicar entradas e comandos. 3. IA. 4. Movimento e física. 5. Balística e dano. 6. Sobrevivência. 7. Gerar eventos e snapshots. 8. Persistir se for a hora.

### 4.4 Fronteiras com a engine

```csharp
public interface IWorldQuery {
    MoveResult MoveCapsule(Vector3 from, Vector3 motion, CapsuleShape shape);
    bool Raycast(Vector3 from, Vector3 to, RayMask mask, out RayHit hit);
}
public interface ITransport {
    void Send(PeerId peer, Channel channel, ReadOnlySpan<byte> payload);
    bool TryReceive(out Packet packet);
    void Poll();
    void Disconnect(PeerId peer, DisconnectReason reason);
}
public interface IWorldStore { /* load/save de jogadores, contêineres, estruturas */ }
```

`Vector3` no Core é `System.Numerics.Vector3`. A conversão para Godot fica em `game/Shared`.
Fakes de todas as interfaces ficam em `tests/`. `LoopbackTransport` simula latência, perda e reordenação.

---

## 5. Rede

### 5.1 Modelo

Snapshots saem a **15 Hz** (um a cada 2 ticks).

| O quê | Técnica |
|---|---|
| Meu personagem | Predição no cliente + reconciliação |
| Outros jogadores, Ocos, veículos | Interpolação com atraso de 2 snapshots (~133 ms) |
| Tiros | Cliente mostra o disparo; servidor decide o acerto |
| Inventário e construção | Comandos confiáveis, validados no servidor |

### 5.2 Canais

| Canal | Tipo | Uso |
|---|---|---|
| 0 | Confiável ordenado | Conexão, chat, controle |
| 1 | Confiável ordenado | Inventário, construção, eventos do mundo |
| 2 | Não confiável | Entradas e snapshots |

### 5.3 Mensagens

Todo pacote: `byte MessageType` + corpo binário little-endian via `PacketWriter`/`PacketReader` próprios. Sem reflexão, sem JSON na rede.

| Mensagem | Direção | Conteúdo principal |
|---|---|---|
| Hello | C→S | versão do protocolo, id e nome do jogador, senha |
| Welcome / Reject | S→C | EntityId, tick atual, hash dos dados / motivo |
| Input | C→S | últimos 3 comandos: seq, botões, yaw, pitch |
| Snapshot | S→C | tick, último seq processado, estado próprio, entidades |
| InvCommand | C→S | cmdId, tipo, origem, destino, quantidade |
| InvResult / InvDelta | S→C | aceito ou recusado / mudanças |
| Fire | C→S | seq, tick visto, origem, direção |
| Event | S→C | tiro, impacto, dano, morte, som |
| BuildCommand | C→S | peça, posição, rotação |

Posição: 3 `int32` em centímetros. Ângulos: 16 bits. Snapshot com no máximo 1200 bytes; se passar, priorize por distância e tempo sem atualização.

### 5.4 Predição

```
Cliente, a cada tick:
  cmd = lerEntrada(); seq++
  estado = Movement.Step(estado, cmd, world)   // mesmo código do servidor
  guardar (seq, cmd, estado); enviar os últimos 3 cmds

Ao receber snapshot (ackSeq, estadoServidor):
  descartar seq <= ackSeq
  se distância(previsto[ackSeq], estadoServidor) > 0.05 m:
     estado = estadoServidor; reaplicar cmds pendentes
     suavizar a correção visual em 100 ms
```

`Movement.Step` fica no Core e usa apenas `IWorldQuery`. **Não use `MoveAndSlide()`** na simulação; implemente `MoveCapsule` com `PhysicsServer3D.BodyTestMotion`. Não assuma física determinística entre máquinas.

### 5.5 Compensação de atraso

O servidor guarda 1 s de posições das hitboxes. Ao processar `Fire`, volta ao tick que o atirador via, com limite de 250 ms. As hitboxes são cápsulas e caixas testadas no Core.

### 5.6 Interesse

Grade de células de 64 m. Cada jogador recebe entidades num raio de 3 células. Contêiner: conteúdo enviado só a quem o abriu.

### 5.7 Segurança mínima

- Validar tamanho, tipo e faixa de todo campo. Pacote inválido desconecta.
- Limite de mensagens por segundo por tipo.
- Conferir alcance, linha de visão, cadência, munição e posse do item.
- Nunca confiar em posição, dano ou inventário enviados pelo cliente.
- A identificação por GUID local é **provisória** e não é segura para servidor público.

---

## 6. Sistemas de jogo

Valores iniciais. Todos vão para `data/`.

### 6.1 Itens

`ItemDefinition` (imutável, do JSON) + `ItemInstance` (estado). Comportamento vem de **componentes**, sem herança.

Componentes: `Size`, `Weight`, `Stackable`, `Durability`, `Container`, `Wearable`, `AttachmentSlots`, `Attachment`, `Firearm`, `Magazine`, `Ammo`, `Melee`, `Consumable`, `ArmorPlate`.

```json
{
  "id": "rifle_ranger",
  "name": "Fuzil Ranger",
  "components": {
    "size": { "w": 4, "h": 2 },
    "weight": { "kg": 3.1 },
    "firearm": { "caliber": "5.56", "rpm": 600, "modes": ["semi", "auto"] },
    "attachmentSlots": [
      { "slot": "optic", "rail": "picatinny" },
      { "slot": "muzzle", "rail": "thread_556" },
      { "slot": "magazine", "rail": "mag_556" }
    ]
  }
}
```

Regras de carregamento: ids únicos; referências existentes; erro claro com arquivo e campo; hash dos dados enviado no `Welcome`.

### 6.2 Inventário

- `Container` = grade W x H. Itens podem girar 90 graus.
- Acessórios são filhos do item. A árvore não pode ter ciclos e tem profundidade máxima 4.
- Comandos: `Move`, `Split`, `Merge`, `Swap`, `Attach`, `Detach`, `Equip`, `Drop`, `PickUp`, `Use`.
- Cada comando é atômico: aplica tudo ou nada.
- **Invariantes (testar com sequências aleatórias):** nenhum item duplica ou some; nada sobrepõe; pilha entre 1 e o máximo.
- O cliente aplica otimista, enfileira e desfaz se o servidor recusar.

### 6.3 Peso e movimento

- Velocidades (m/s): agachado 2,0; andando 3,5; correndo 6,0.
- Cápsula: raio 0,35 m; altura 1,8 m (agachado 1,2 m). Pulo de 1,0 m, gravidade 9,81, rampa máxima de 45 graus.
- `fator = clamp(1 - max(0, peso - 20) * 0.01, 0.5, 1.0)`.
- Stamina 0–100: correr gasta 10/s; recupera 15/s após 1 s.

### 6.4 Combate

- Vida 100. Multiplicadores: cabeça 2,5; tronco 1,0; membros 0,7.
- Projétil simulado por tick: velocidade inicial da munição, gravidade 9,81, arrasto linear. Teste de segmento entre posição anterior e nova.
- Fuzil 5.56: dano 35, 850 m/s. Pistola 9 mm: dano 25, 360 m/s. Machado: 40.
- Placa de armadura: protege só o tronco, absorve `min(dano * absorção, durabilidade)` e perde esse valor. Absorção 0,7.
- Sangramento: chance de 25% em acerto sem armadura; 1 de vida/s até usar bandagem.
- Recuo e espalhamento calculados no Core, com semente por tiro igual nos dois lados.
- Corpo a corpo: varredura em vários pontos durante a janela do golpe; um alvo é atingido uma vez por golpe.

### 6.5 Sobrevivência

Fome e sede 0–100. Fome cai 100 em 60 min; sede em 40 min. Em zero: 0,5 de vida/s cada. Nutrição detalhada fica para depois.

### 6.6 Ocos (IA)

Estados: `Idle → Wander → Investigate → Chase → Attack → Dead`.
- Visão: cone de 110 graus, 30 m (10 m à noite), com raycast.
- Audição: eventos de ruído com raio (passo 8 m, correr 20 m, tiro 150 m).
- Vida 80, dano 12, intervalo 1,2 s.
- IA pensa a 5 Hz, escalonada entre os ticks; movimento a 30 Hz. Sem jogador a 150 m, o Oco dorme.
- Caminho com `NavigationServer3D`, atrás de uma interface.

### 6.7 Loot, crafting e construção

- Pontos de loot com tabela ponderada; reaparecem após 15 min sem jogador a 50 m.
- Receita: entradas, ferramentas, estação, tempo, saída. Fila de até 8; ingredientes reservados ao enfileirar e devolvidos ao cancelar.
- **Ferramenta única de construção:** um item abre o menu radial e mostra o fantasma da peça.
- Peças: fundação, parede, parede com porta, parede com janela, piso, teto, escada, porta. Encaixe por sockets em grade de 3 m.
- Cada peça tem vida; sem apoio até uma fundação, desmorona. Porta tem código de 4 dígitos, com limite de tentativas.

### 6.8 Veículo

`RigidBody3D` com suspensão por 4 raycasts, simulado no servidor. Na 0.1 o motorista envia acelerador, freio e volante e vê o estado interpolado. Predição do motorista fica para depois. Passageiros são presos a assentos.

### 6.9 Persistência

Tabelas: `meta(schema_version, seed)`, `players`, `containers`, `structures`, `vehicles`. Itens serializados como blob versionado. Salvar a cada 60 s, ao desconectar e ao encerrar, dentro de transação. Toda mudança de formato traz migração e teste.

---

## 7. Qualidade

`tools/check.sh` faz, parando no primeiro erro (abaixo está a versão final: no M0, cada linha entra quando a parte que ela testa existir; o CI precisa instalar o Godot .NET 4.8 e o SDK do .NET 10):

```bash
#!/usr/bin/env bash
set -euo pipefail
: "${GODOT:?defina GODOT com o caminho do Godot .NET 4.8}"
dotnet format Rescaldo.sln --verify-no-changes
dotnet build Rescaldo.sln -warnaserror
dotnet test tests/Core.Tests --no-build
"$GODOT" --headless --path game --import
"$GODOT" --headless --path game -- --scenario=all
```

- Cada cenário termina o processo com código 0 (passou) ou 1 (falhou) e tem tempo limite de 60 s.
- Cenários de rede rodam com 100 ms de latência e 2% de perda.
- Monte cenas de protótipo **por código**. Deixe `.tscn` apenas como raiz simples; não edite UIDs à mão.
- Orçamentos da 0.1: tick do servidor abaixo de 15 ms com 16 bots e 100 Ocos; menos de 20 KB/s de descida por jogador.

---

## 8. Riscos

| Risco | Resposta |
|---|---|
| Predição instável | Resolver no M2 antes de qualquer conteúdo |
| Duplicação de itens | Comandos atômicos e teste com sequências aleatórias |
| Modelo usar API antiga do Godot | Regra "não invente API" e build obrigatório |
| Godot não escalar para mapas grandes | Manter 1 km na 0.1 e medir no M7 |
| Escopo crescer | Ideia nova vai para `docs/DECISIONS.md`, não para o código |
| Sensação de jogo ruim | Marcos com teste **[HUMANO]** |

---

## 9. Roadmap

Sem datas. Um marco só termina quando o portão dele passa.

### M0 — Fundação
| ID | Tarefa | Pronto quando |
|---|---|---|
| M0-01 | Solução, pastas, `global.json`, `.gitignore`, LFS | `dotnet build` passa |
| M0-02 | Projeto Godot C# referenciando o Core | `--headless --quit` sai com 0 |
| M0-03 | `tools/check.sh` e CI | CI verde num commit vazio |
| M0-04 | `ArchitectureTests` | Falha se o Core referenciar Godot |
| M0-05 | Boot com `--server`, `--client`, `--scenario=` | Cenário `boot` passa |
| M0-06 | `IRandom`, `Tick`, logger, `tuning.json` | Testes de semente e de carga |

**Portão:** check.sh verde do zero em um clone novo.

### M1 — Movimento local
| ID | Tarefa | Pronto quando |
|---|---|---|
| M1-01 | `IWorldQuery` e fake de plano e paredes | Testes de colisão no fake |
| M1-02 | `Movement.Step`: andar, correr, agachar | Velocidades da seção 6.3 |
| M1-03 | Pulo, gravidade, rampas, degraus de 0,3 m | Testes por caso |
| M1-04 | Adaptador `BodyTestMotion` | Cenário: atravessa rampa sem cair |
| M1-05 | Câmera em 1ª pessoa, entrada, mapa de caixas | **[HUMANO]** andar e aprovar a sensação |

### M2 — Rede
| ID | Tarefa | Pronto quando |
|---|---|---|
| M2-01 | `PacketWriter`/`Reader` | Ida e volta de todos os tipos; lixo não derruba |
| M2-02 | `ITransport`, `Loopback`, ENet; Hello/Welcome | 2 clientes conectam no cenário |
| M2-03 | Entrada, predição e reconciliação | Erro médio < 5 cm sob latência e perda |
| M2-04 | Snapshots e interpolação de remotos | Sem salto maior que 0,5 m no cenário |
| M2-05 | Interesse por grade | Entidade distante não é enviada |
| M2-06 | Cliente bot (`--bot`) | 16 bots andam por 60 s sem erro |
| M2-07 | Single-player com servidor local | Mesmo caminho de código do dedicado |

**Portão [HUMANO]:** duas pessoas em máquinas diferentes andam juntas sem tranco visível.

### M3 — Itens e inventário
| ID | Tarefa | Pronto quando |
|---|---|---|
| M3-01 | Definições JSON e validação | Arquivo inválido gera erro com campo |
| M3-02 | Grade, encaixe, rotação | Testes de borda e sobreposição |
| M3-03 | Todos os comandos de inventário | 10.000 sequências aleatórias sem violar invariantes |
| M3-04 | Roupas, bolsos, peso | Peso altera velocidade no servidor |
| M3-05 | Replicação, fila otimista, rollback | Recusa do servidor restaura o cliente |
| M3-06 | Itens no chão e contêineres | Dois clientes disputam: só um leva |
| M3-07 | Interface de arrastar e soltar | **[HUMANO]** aprovar uso |

### M4 — Combate
| ID | Tarefa | Pronto quando |
|---|---|---|
| M4-01 | Vida, hitboxes, dano, morte, renascimento | Testes de multiplicadores |
| M4-02 | Balística | Queda e tempo de voo batem com o cálculo |
| M4-03 | Armas, carregadores, calibre, cadência | Sem tiro acima do rpm ou sem munição |
| M4-04 | Compensação de atraso | Acerta alvo em movimento com 150 ms |
| M4-05 | Acessórios mudam atributos | Teste por acessório |
| M4-06 | Armadura, sangramento, bandagem | Testes da seção 6.4 |
| M4-07 | Corpo a corpo | 1 acerto por alvo por golpe |
| M4-08 | Recuo, sons, efeitos provisórios | **[HUMANO]** aprovar o tiro |

### M5 — Sobrevivência e Ocos (primeira fatia jogável)
| ID | Tarefa | Pronto quando |
|---|---|---|
| M5-01 | Fome, sede, stamina, consumo | Testes com relógio simulado |
| M5-02 | Máquina de estados dos Ocos | Testes de cada transição |
| M5-03 | Visão, audição, navegação | Cenário: Oco contorna parede e alcança |
| M5-04 | Spawn, sono e orçamento de IA | 100 Ocos dentro do limite do tick |
| M5-05 | Loot com tabelas e reaparecimento | Distribuição confere em teste estatístico |
| M5-06 | HUD, menu, morte | **[HUMANO]** |

**Portão [HUMANO]:** 30 minutos de jogo em grupo: saquear, lutar, morrer, voltar. Se não for divertido, ajustar antes do M6.

### M6 — Crafting e base
| ID | Tarefa | Pronto quando |
|---|---|---|
| M6-01 | Coleta de madeira, pedra, metal | Ferramenta errada rende menos |
| M6-02 | Receitas e fila | Cancelar devolve tudo, sem duplicar |
| M6-03 | Ferramenta de construção e sockets | Servidor recusa sobreposição e fora de alcance |
| M6-04 | Dano e apoio estrutural | Remover apoio derruba o que depende |
| M6-05 | Porta com código e permissões | Tentativas limitadas |

### M7 — Persistência, mundo e desempenho
| ID | Tarefa | Pronto quando |
|---|---|---|
| M7-01 | SQLite e migrações | Reiniciar o servidor preserva tudo |
| M7-02 | Queda durante salvamento | Banco continua íntegro |
| M7-03 | Mapa de 1 km em blocos | **[HUMANO]** |
| M7-04 | Ciclo dia e noite | Sincronizado; afeta a visão dos Ocos |
| M7-05 | Snapshot delta com confirmação | Banda dentro do orçamento |
| M7-06 | Perfil com 16 bots e 100 Ocos | Relatório em `docs/` e metas cumpridas |

### M8 — Veículo
| ID | Tarefa | Pronto quando |
|---|---|---|
| M8-01 | Suspensão e direção | Sobe rampa sem capotar no cenário |
| M8-02 | Assentos, entrar e sair | Dois não ocupam o mesmo assento |
| M8-03 | Combustível, dano, porta-malas | Persistem |
| M8-04 | Replicação e ajuste | **[HUMANO]** dirigir com 100 ms |

### M9 — Fechamento da 0.1
| ID | Tarefa | Pronto quando |
|---|---|---|
| M9-01 | Exportar cliente Windows/Linux e servidor Linux | Build limpo roda em máquina sem SDK |
| M9-02 | Configuração do servidor, senha, admin, logs | Documentado |
| M9-03 | Fuzz do protocolo e limites | 1 h sem queda |
| M9-04 | Opções: teclas, vídeo, áudio | **[HUMANO]** |
| M9-05 | Guia de instalação e créditos | Outra pessoa hospeda seguindo o guia |

### Depois da 0.1 (ordem sugerida)
1. Clima e temperatura. 2. Caça e agricultura. 3. Eletricidade e torretas. 4. Novos tipos de Oco. 5. NPCs e missões. 6. Modding. 7. Excursões. 8. Autenticação de verdade (por exemplo, Steam).

---

## Apêndice A — `docs/STATUS.md`

```
# Status
Tarefa atual: M0-01
Concluídas:
Bloqueios:
APIs não verificadas:
Aguardando humano:
Decisões recentes:
```

## Apêndice B — Mensagem para abrir cada sessão

```
Leia docs/PLAN.md (seções 0 e 3) e docs/STATUS.md.
Execute somente a próxima tarefa do roadmap, seguindo o ciclo 0.1.
Ao final, mostre a saída do check.sh e o que mudou.
```

## Fontes sobre o Unturned II

- https://unturned.wiki.gg/wiki/Unturned_II
- https://wiki.smartlydressedgames.com/wiki/Upcoming_features_(U4)
- https://blog.smartlydressedgames.com/2022/05/11/unturned-ii-development-paused/
- https://blog.smartlydressedgames.com/2023/06/11/one-year-later
- https://blog.smartlydressedgames.com/2018/02/13/unturned-4-x-devlog-005/
- https://blog.smartlydressedgames.com/posts/2019-05-03-unturned-ii-devlog-020/
- https://blog.smartlydressedgames.com/posts/2019-07-19-unturned-ii-devlog-024/
- https://blog.smartlydressedgames.com/unturned-ii-devlog-027
- https://blog.smartlydressedgames.com/unturned-ii-devlog-030/
- https://blog.smartlydressedgames.com/posts/2020-11-12-unturned-ii-devlog-041/
- https://blog.smartlydressedgames.com/unturned-ii-devlog-042
- https://cdkeyprices.com/news/unturned-source-code-released-on-github-by-smartly-dressed-games
