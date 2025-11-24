# 🐍 Projeto Leviatã  
**Um RPG de console com combate, escolhas, classes, habilidades, efeitos visuais, trilha sonora dinâmica e um sistema completo de narrativa e progressão.**

<img src="https://img.shields.io/badge/Status-Em%20Desenvolvimento-blue?style=for-the-badge"/>
<img src="https://img.shields.io/badge/Plataforma-.NET%206-green?style=for-the-badge"/>
<img src="https://img.shields.io/badge/Tipo-Console%20RPG-yellow?style=for-the-badge"/>

---

## 📖 Sobre o Projeto

**Projeto Leviatã** é um RPG baseado em console, criado do zero e inspirado em sistemas clássicos de batalha, escolhas narrativas e elementos de jogo modernos como:

- 🎮 Sistema de classes  
- 🗡️ Combate com habilidades e efeitos de status  
- 👹 Inimigos inteligentes com comportamentos configuráveis  
- 🌩️ Efeitos visuais no console (shake, glitch, fade, etc)  
- 🎵 Trilha sonora simulada e efeitos sonoros  
- 🧪 Sistema de poções, armas e itens  
- 🧠 IA Básica (AIType)  
- 💾 Sistema de salvamento  
- 📜 Missões (quests)  
- 🧭 Mundo e mapa  
- 👁️ Interface em texto com animações e transições

Este projeto foi desenvolvido inteiramente em C#, com organização modular e arquitetura escalável.

---

## 📂 Estrutura do Projeto


### Principais destaques:

### 🧩 **Core**  
Núcleo do jogo — gerenciamento do loop principal, mundo, inicialização.

### ⚙️ **Managers**  
Controladores especializados:
- **ArtManager** → telas, artes ASCII, transições  
- **AudioManager** → efeitos sonoros  
- **BatalhaManager** → lógica de combate  
- **DialogueManager** → diálogos cinemáticos  
- **EfeitosVisuais** → shake, fade, glitch  
- **NemesisManager** → sistema futuro de perseguição dinâmica  
- **SaveManager** → salvar/carregar progresso  

### 🧙‍♂️ **Gameplay (Abilities, Classes, Items, Quests)**  
Mecânicas como habilidades, inventário, classes, armas e missões.

### 🌍 **World**  
Sistema de mapas e exploração.

---

## 🚀 Como Rodar

1. Instale o **.NET 6 SDK**  
2. No terminal, execute:

```bash
dotnet run
O jogo iniciará no console automaticamente.

🛠️ Tecnologias Utilizadas

C# (.NET 6)

Programação orientada a objetos

Arquitetura modular

Console avançado (cores, animações, efeitos)

🔥 Funcionalidades Futuras

Sistema de chefes

Sistema Nemesis completo

Sistema de crafting

Inventário visual no console

Histórias ramificadas

Save slots múltiplos

👤 Autor

Filipe Santos Araújo
GitHub: https://github.com/felpscybernet

📄 Licença

Licença MIT — sinta-se livre para modificar e evoluir o projeto.
