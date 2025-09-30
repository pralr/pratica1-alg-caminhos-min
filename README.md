# Algoritmos de Caminho Mínimo

## Cenários

### Cenário 1 – Algoritmo de Floyd–Warshall
- **Arquivo:** `cenario1.cs`
- **Entrada:** `referencias/graph1.txt`

### Cenário 2 – Algoritmo de Bellman–Ford
- **Arquivo:** `cenario2.cs`
- **Entrada:** `referencias/graph2.txt`

---

### Pré-requisitos

- **Visual Studio 2019/2022** com suporte a **.NET Desktop Development**  
  **ou**  
- **SDK .NET 6+** para rodar via linha de comando

---

## Como rodar no Visual Studio

### Passo 1: Abrir o projeto
1. Abra o **Visual Studio**.
2. Vá em **File → Open → Project/Solution**.
3. Selecione a solução deste projeto.

### Passo 2: Alterar o Startup Project
Para escolher qual arquivo `Main` será executado:

1. No **Solution Explorer**, clique com o botão direito no **projeto** (não no arquivo individual) que contém os programas.  
2. Selecione **Properties**.
3. Vá até a aba **Application** (Aplicativo).  
4. No campo **Startup object** (Objeto de inicialização), escolha a classe que contém o `Main` que deseja executar:
   - `FloydWarshall` → Cenário 1 (Floyd–Warshall)  
   - `BellmanFord` → Cenário 2 (Bellman–Ford)
5. Salve as alterações (**Ctrl + S**).

### Passo 3: Executar
- **Ctrl + F5** → Executar sem depuração  
- **F5** → Executar com depuração

O programa irá ler automaticamente o arquivo de entrada correspondente da pasta `referencias` e exibir os resultados no console. No entanto, coloque uma parada (debugg) no final do código, caso contrário, o mesmo irá fechar rapidamente.

> **Importante:** pode ser necessário ajustar o caminho do arquivo caso o Visual Studio não encontre automaticamente. 
> Para alternar entre os cenários, basta alterar o **Startup Project** conforme o passo 2.
