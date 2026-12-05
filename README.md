# 🎮 Jogo de Plataforma 2D - Unity Engine

Projeto desenvolvido em **C#** na **Unity Engine** como entrega acadêmica da disciplina de *Game Development*, contemplando mecânicas fundamentais de jogos de plataforma 2D, progressão de níveis, sistema de HUD e feedback audiovisual.

---

## 📋 Funcionalidades Implementadas

* **Movimentação Completa (`PlayerController.cs`):**
  * **Andar e Correr:** Deslocamento horizontal fluido com aceleração ao pressionar `Shift`.
  * **Pulo com Verificação de Chão:** Uso de `Physics2D.OverlapCircle` para evitar pulos infinitos no ar.
  * **Sistema de Escalada:** Detecção de escadas/cipós via `OnTriggerEnter2D` com anulação temporária da gravidade (`gravityScale = 0`).
  * **Controle de Animações:** Integração direta com o `Animator Controller` (`Velocidade`, `NoChao`, `Correndo`, `Escalando`).
* **Gerenciamento de Jogo e HUD (`GameManager.cs`):**
  * Controle centralizado de **vidas** e **pontuação** em tempo real na interface (UI).
  * Disparo de efeitos sonoros (`AudioSource.PlayOneShot`) para coleta de itens e dano.
  * Reinício automático da cena ao zerar as vidas e transição fluida entre fases.
* **Objetos Interativos Modulares (`ItemInterativo.cs`):**
  * Script reutilizável configurado via `enum` para **Coletáveis**, **Armadilhas/Inimigos** e **Portais de Fim de Fase**.

---

## 🕹️ Controles

| Ação | Tecla |
| :--- | :--- |
| **Mover (Esquerda / Direita)** | `A` / `D` ou `Setas Direcionais` |
| **Correr** | Segurar `Left Shift` |
| **Pular** | `Espaço` |
| **Escalar (Subir / Descer)** | `W` / `S` ou `Seta para Cima / Baixo` (em contato com escadas) |

---

## 📁 Estrutura de Pastas

```text
├── Scripts/
│   ├── PlayerController.cs   # Física, movimentação, pulo, escalada e animações
│   ├── GameManager.cs        # HUD, vidas, pontuação, áudio SFX e troca de cenas
│   └── ItemInterativo.cs     # Lógica modular de coletáveis, dano e fim de fase
└── README.md                 # Documentação técnica do projeto
```


