# Estacionamento com Lógica Fuzzy — C# / Windows Forms

Simulação de um **controlador fuzzy** que conduz um carro até a vaga de estacionamento, desenvolvida em **2015** como trabalho da disciplina de **Inteligência Computacional** do curso de Ciência da Computação (Unifeso).

O usuário informa a posição inicial do carro (`X`, `Y`) e o ângulo `Phi`; a cada passo, o sistema de inferência fuzzy decide quanto girar o volante (`Theta`) e a interface desenha a trajetória até a vaga.

## Como funciona

**Entradas (variáveis linguísticas)**

| Variável | Universo | Conjuntos fuzzy (funções trapezoidais) |
|---|---|---|
| `X` — posição horizontal | 0 a 100 | Antes · Meio · Depois |
| `Phi` — ângulo do carro | −90° a 270° | Sudeste · Leste · Nordeste · Norte · Noroeste · Oeste · Sudoeste |

**Saída**

| Variável | Universo | Conjuntos fuzzy |
|---|---|---|
| `Theta` — giro do volante | −30° a 30° | Direita · Frente · Esquerda |

**Base de regras:** 21 regras do tipo `SE X é Antes E Phi é Norte ENTÃO Theta é Direita`, cobrindo todas as combinações de posição e ângulo.

**Inferência e defuzzificação:** sistema de inferência Mamdani com defuzzificação pelo **centroide** (1000 intervalos).

**Modelo de movimento:** a cada iteração, `Phi = Phi + Theta`, `X = X + cos(Phi)` e `Y = Y + sen(Phi)`, até o carro chegar à vaga (`Y ≥ 96`).

## Tecnologias

- C# / .NET Framework 4.8 (originalmente 4.0 Client Profile, atualizado pelo Visual Studio)
- Windows Forms (desenho da pista, do carro e da vaga)
- [AForge.NET](http://www.aforgenet.com/) — biblioteca `AForge.Fuzzy` para conjuntos, variáveis linguísticas, regras e defuzzificação

## Como executar

Requisitos: Windows e Visual Studio com suporte a .NET Framework (desktop).

1. Abra `EstacionamentoFuzzy.sln` no Visual Studio.
2. As DLLs do AForge.NET 2.2.5 já estão em `lib/AForge` (licença LGPL v3), então não é preciso instalar nada.
3. Execute, informe `X`, `Y` e `Phi` (ex.: `X = 0`, `Y = 20`, `Phi = 0`) e clique em **Iniciar**.

## Estrutura

```
EstacionamentoFuzzy.sln
EstacionamentoFuzzy/
├── Form1.cs           Controlador fuzzy (evalFis), modelo de movimento e desenho do carro
├── Form1.Designer.cs  Interface (campos X, Y, Phi, pista e vaga)
├── Program.cs         Ponto de entrada
lib/AForge/            AForge.dll e AForge.Fuzzy.dll (AForge.NET 2.2.5, LGPL v3)
```

## Observações

- O `Form1.cs` mantém comentada a primeira versão das funções de pertinência e das regras, que foi ajustada até o carro chegar à vaga de forma estável.
- Na época, o projeto se chamava `WindowsFormsApplication2`; foi renomeado para `EstacionamentoFuzzy`. A lógica foi mantida como entregue.

## O que eu faria diferente hoje

- Montar o sistema fuzzy uma única vez, e não a cada passo da simulação.
- Separar o controlador fuzzy da interface, para testar as regras com testes unitários.
- Animar com `Timer` em vez de `Thread.Sleep` na thread da interface.
- Exibir a trajetória completa e permitir comparar conjuntos de regras.

## Autor

**Renato Lemos** · [LinkedIn](https://www.linkedin.com/in/renato-lemos-limongi/) · [GitHub](https://github.com/limongi1234)
