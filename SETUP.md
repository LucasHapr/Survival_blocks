# SETUP — Passo a passo no Editor do Unity

Este documento cobre **tudo que precisa ser feito dentro do Editor do Unity** (criar
objetos, prefabs, UI, tags, arrastar referências e Build Settings). Os scripts já estão
prontos em `Assets/Scripts/`. Siga na ordem.

> Projeto: Unity 6 LTS, Built-In Render Pipeline, Active Input Handling = **Both**.
> UI usando **Text legado** (UnityEngine.UI), não TextMeshPro.

---

## 1. Criar a cena "game"

1. `File > New Scene` (Basic / Built-in). Salve em `Assets/Scenes/` com o nome **`game`**.
2. **Chão (Plane):**
   - `GameObject > 3D Object > Plane`.
   - Renomeie para **Chao**.
   - Transform: Position `(0, 0, 0)`, **Scale `(2, 1, 2)`**.
   - (Um Plane com escala 2 cobre de -10 a +10 em X e Z → por isso os limites usam ~9.)
3. **Jogador (Cubo):**
   - `GameObject > 3D Object > Cube`. Renomeie para **Jogador**.
   - Position `(0, 0.5, 0)` (apoiado no chão).
   - `Add Component > Rigidbody`. Marque **Is Kinematic** = ✔ (assim o cubo não cai
     por gravidade, mas ainda dispara eventos de trigger).
   - O Cube já vem com **Box Collider** — deixe **Is Trigger desmarcado** no jogador
     (quem é trigger é o obstáculo).
   - `Add Component > Jogador` (o script). Configure no Inspector:
     - `Velocidade` = 8
     - `Limite X` = 9
     - `Limite Z` = 9
     - `Game Manager` = (deixe vazio por enquanto; arrastamos no passo 7).
4. **Câmera de cima:**
   - Selecione a **Main Camera**.
   - Position `(0, 18, 0)`, Rotation `(90, 0, 0)` (olhando direto para baixo).
   - (Opcional) Projection = Perspective; ajuste o Field of View se quiser ver todo o chão.

---

## 2. Criar a Tag "Obstaculo"

1. Selecione qualquer objeto e abra o dropdown **Tag** no topo do Inspector →
   `Add Tag...`.
2. No painel **Tags & Layers**, clique no `+` e adicione exatamente: **`Obstaculo`**
   (sem acento, igual ao usado no código com `CompareTag("Obstaculo")`).

---

## 3. Criar o prefab Obstaculo

1. `GameObject > 3D Object > Cube`. Renomeie para **Obstaculo**.
2. No topo do Inspector, defina a **Tag = `Obstaculo`** (a que você criou no passo 2).
3. No **Box Collider**, marque **Is Trigger** = ✔.
4. `Add Component > Obstaculo` (o script). Defina `Velocidade Queda` = 6.
   - (Não precisa de Rigidbody — o movimento é feito pelo script via Translate.)
5. Crie a pasta `Assets/Prefabs/` (se não existir).
6. **Arraste o objeto Obstaculo da Hierarchy para `Assets/Prefabs/`** para criar o prefab.
7. **Apague o Obstaculo da Hierarchy** (a cena não deve ter um obstáculo solto; só o
   Spawner vai instanciá-los).

---

## 4. Criar o Spawner

1. `GameObject > Create Empty`. Renomeie para **Spawner**. Position `(0, 0, 0)`.
2. `Add Component > Spawner` (o script). Configure no Inspector:
   - `Obstaculo Prefab` = arraste o prefab `Assets/Prefabs/Obstaculo`.
   - `Intervalo` = 1
   - `Altura Spawn` = 12
   - `Limite X` = 9
   - `Limite Z` = 9

---

## 5. Montar a UI

1. **Canvas + placar:**
   - `GameObject > UI > Canvas` (cria também o EventSystem — necessário para botões).
   - `GameObject > UI > Text - Legacy` dentro do Canvas. Renomeie para **TextoPontuacao**.
   - Ancore no canto superior esquerdo; texto inicial: `Tempo: 0.0s`. Aumente o Font Size
     (ex.: 28) e a cor para ficar visível.
2. **Painel de Game Over:**
   - Clique direito no Canvas → `UI > Panel`. Renomeie para **PainelGameOver**.
     (deixe-o ativo por enquanto para conseguir montar o conteúdo; vamos desativá-lo no fim).
   - Dentro do PainelGameOver:
     - `UI > Text - Legacy` → renomeie para **TextoFinal**. Centralize. Texto exemplo:
       `Voce sobreviveu 0.0s`.
     - `UI > Button - Legacy` → renomeie para **BotaoReiniciar**. Mude o Text filho do
       botão para **Reiniciar**.

---

## 6. Criar o GameManager

1. `GameObject > Create Empty`. Renomeie para **GameManager**.
2. `Add Component > GameManager` (o script).

---

## 7. Arrastar todas as referências (a "fiação")

> Esta é a parte que o código **não pode** fazer por você.

No objeto **GameManager** (Inspector do componente GameManager):
- `Texto Pontuacao` ← arraste **TextoPontuacao**.
- `Painel Game Over` ← arraste **PainelGameOver**.
- `Texto Final` ← arraste **TextoFinal**.

No objeto **Jogador** (Inspector do componente Jogador):
- `Game Manager` ← arraste o objeto **GameManager**.

No botão **BotaoReiniciar** (componente Button → lista **On Click ()**):
- Clique no `+`.
- Arraste o objeto **GameManager** para o campo de objeto.
- No dropdown da função, escolha **GameManager > Reiniciar ()**.

**Por fim, desative o painel:** selecione **PainelGameOver** e **desmarque o checkbox**
ao lado do nome no topo do Inspector (deixe-o inativo). O script o reativa no Game Over.

---

## 8. Criar a cena Menu

1. `File > New Scene`. Salve em `Assets/Scenes/` como **`Menu`**.
2. **Música:**
   - `GameObject > Audio > Audio Source`. Renomeie para **Musica**.
   - No Audio Source: arraste seu arquivo de áudio para o campo **AudioClip**.
   - Marque **Play On Awake** = ✔ e **Loop** = ✔.
   - Coloque seu arquivo de música em `Assets/Audio/` (crie a pasta se precisar).
3. **Botão Jogar:**
   - `GameObject > UI > Canvas` (cria EventSystem junto).
   - `UI > Button - Legacy` dentro do Canvas. Renomeie para **BotaoJogar**.
     Mude o Text filho para **Jogar**.
   - Crie um objeto vazio (`Create Empty`) chamado **MenuController** e
     `Add Component > goToGame` (o script).
   - No botão **BotaoJogar** → **On Click ()** → `+`:
     - Arraste o objeto **MenuController** para o campo de objeto.
     - Função: **goToGame > ChangeScene (string)**.
     - No campo de texto que aparece, digite exatamente: **`game`** (nome da cena de jogo).

---

## 9. Build Settings (ordem das cenas)

1. `File > Build Settings` (ou `Build Profiles` no Unity 6).
2. Abra a cena **Menu** e clique **Add Open Scenes** (ou arraste-a para a lista).
3. Faça o mesmo com a cena **game**.
4. Garanta a ordem dos índices:
   - **Menu = índice 0** (primeira cena a carregar).
   - **game = índice 1**.
   - Se estiver fora de ordem, arraste na lista para corrigir.

---

## 10. Testar

1. Abra a cena **Menu** e dê Play. A música deve tocar e o botão **Jogar** deve levar à
   cena `game`.
2. Na cena `game`: mova com **W A S D**, os obstáculos caem, o tempo sobe no placar.
3. Ao ser atingido: o painel de Game Over aparece com o tempo final e o jogo congela.
4. Clique **Reiniciar** para recomeçar.

> **Atenção a acentos:** a Tag deve ser `Obstaculo` (sem acento) para bater com
> `CompareTag("Obstaculo")` no código. O nome da cena no botão do menu deve ser `game`
> (mesma grafia usada no `ChangeScene("game")`).
