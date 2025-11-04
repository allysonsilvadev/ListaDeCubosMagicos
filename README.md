[README_ListaDeCubosMagicos.md](https://github.com/user-attachments/files/23344996/README_ListaDeCubosMagicos.md)
# ListaDeCubosMagicos 🧊

Projeto em **C# (.NET)** para organizar e manipular uma lista de *cubos mágicos* (ex.: Rubik's). 
Ideal para treinar **lógica**, **coleções**, **LINQ** e **boas práticas** em console app.

![status](https://img.shields.io/badge/status-ativo-brightgreen)
![dotnet](https://img.shields.io/badge/.NET-Console-blueviolet)
![language](https://img.shields.io/badge/language-C%23-blue)

---

## ✨ Funcionalidades (exemplos)
- Listar cubos cadastrados (marca, modelo, ordem/tamanho, observações)
- Adicionar/editar/remover cubos
- Filtrar por **ordem** (2x2, 3x3, 4x4, etc.) e **marca**
- Ordenar por **modelo** ou **data de cadastro**
- (Opcional) Persistência simples em arquivo `.json`

> **Dica:** Ajuste esta seção para refletir exatamente o que seu projeto já faz.

---

## 🧱 Tecnologias
- C# 10+
- .NET 6/7/8 (console app)
- LINQ
- (Opcional) `System.Text.Json` para salvar/carregar dados

---

## 🚀 Como rodar
Pré-requisitos: **.NET SDK** instalado — verifique com:
```bash
dotnet --version
```

1. **Clone** o repositório:
```bash
git clone https://github.com/allysonsilvadev/ListaDeCubosMagicos.git
cd ListaDeCubosMagicos
```

2. **Rode** o projeto (caso seja um console app na raiz):
```bash
dotnet run
```

> Se o projeto estiver dentro de uma pasta (ex.: `src/ListaDeCubosMagicos`), use:
> ```bash
> dotnet run --project src/ListaDeCubosMagicos
> ```

---

## 🧩 Exemplo de uso (console)
```text
===== Lista de Cubos Mágicos =====
1) Listar cubos
2) Adicionar cubo
3) Editar cubo
4) Remover cubo
5) Filtrar por ordem
0) Sair
Selecionar: 1

# Saída ilustrativa
- 3x3 | Marca: Gan | Modelo: 356 M | Nota: principal de treino
- 2x2 | Marca: QiYi | Modelo: Warrior | Nota: backup
```

---

## 📂 Estrutura sugerida
```
ListaDeCubosMagicos/
├─ Program.cs
├─ Models/
│  └─ Cubo.cs
├─ Services/
│  └─ CuboService.cs
├─ Data/
│  └─ cubos.json            # (opcional) persistência simples
└─ README.md
```

---

## ✅ Boas práticas aplicadas
- Nomes claros para métodos e variáveis
- Separação de responsabilidades (Models/Services)
- Métodos pequenos e testáveis
- Comentários somente quando necessário
- README completo (você está aqui 😄)

---

## 🧪 Testes (opcional)
Se adicionar testes, uma sugestão de estrutura:
```
tests/
└─ ListaDeCubosMagicos.Tests/
   └─ CuboServiceTests.cs
```
Rodar testes:
```bash
dotnet test
```

---

## 🛠 Próximos passos (ideias)
- Exportar/Importar `.csv`
- Interface em **menu interativo** mais amigável
- Validações mais robustas (ex.: impedir duplicados)
- Suporte a outras coleções (pyraminx, megaminx)

---

## 👤 Autor
**Allyson da Silva Pereira**  
LinkedIn: https://www.linkedin.com/in/allyson-silva-a5558b331  
GitHub: https://github.com/allysonsilvadev

---

## 📄 Licença
Você pode adicionar uma licença (ex.: **MIT**) no repositório para liberar o uso do código.
Crie um arquivo `LICENSE` com o texto da licença escolhida.
