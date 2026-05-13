# 💻 Simulador de Orçamento e Compatibilidade de Hardware

| 🇧🇷 Português | 🇺🇸 English |
| :--- | :--- |
| **Descrição** | **Description** |
| Aplicativo de console em **C#** que auxilia na montagem de um PC, validando o orçamento total e verificando o equilíbrio (gargalo) entre CPU e GPU. | **C#** console application that assists in PC building by validating the total budget and checking the balance (bottleneck) between CPU and GPU. |
| **Funcionalidades** | **Features** |
| - Entrada detalhada de todos os componentes (CPU, GPU, RAM, etc).<br>- Cálculo de custo excedente ou sobra de orçamento.<br>- Alerta inteligente de gargalo (Regra de 40% entre CPU e GPU).<br>- Loop de repetição para múltiplas simulações. | - Detailed input for all components (CPU, GPU, RAM, etc).<br>- Calculation of surplus cost or budget remaining.<br>- Intelligent bottleneck alert (40% rule between CPU and GPU).<br>- Loop structure for multiple simulations. |
| **Tecnologias** | **Technologies** |
| C#, .NET SDK, Git/GitHub. | C#, .NET SDK, Git/GitHub. |

----

## 📋 Lógica de Programação / Programming Logic

| 🇧🇷 PT-BR | 🇺🇸 EN-US |
| :--- | :--- |
| O sistema utiliza uma estrutura de repetição `while` controlada por uma variável booleana. A lógica de compatibilidade verifica se o valor da GPU é inferior a 40% do valor da CPU para alertar sobre um possível desequilíbrio de performance. | The system uses a `while` loop controlled by a boolean variable. The compatibility logic checks if the GPU price is less than 40% of the CPU price to alert about a possible performance imbalance. |

---
Developed by Carlos Eduardo
