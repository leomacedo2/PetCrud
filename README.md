# 🐾 PetCrud - Sistema Veterinário

Um sistema de gerenciamento para clínicas veterinárias focado no cadastro de Animais e Veterinários, desenvolvido com o padrão **MVC (Model-View-Controller)** utilizando **C#** e **ASP.NET Core**.

## 💻 Sobre o Projeto

Este projeto é um CRUD (Create, Read, Update, Delete) em C# ASP.NET Core, desenvolvido para a disciplina ministrada pelo Professor Wallace Oliveira. O objetivo principal é gerenciar os registros de animais em atendimento e o quadro de médicos veterinários da clínica de forma simples e eficiente.

## 🚀 Funcionalidades

* **Gerenciamento de Animais:**
  * Cadastrar novos animais.
  * Visualizar a lista e os detalhes de um animal específico.
  * Editar dados cadastrais (Nome, Idade, Raça).
  * Remover registro de animais do sistema.
* **Gerenciamento de Veterinários:**
  * Cadastrar novos veterinários na equipe.
  * Visualizar informações profissionais de cada médico.
  * Atualizar informações (CRMV, Telefone, Especialidade, etc.).
  * Remover registro de veterinários.

## 🛠️ Tecnologias Utilizadas

* **Linguagem:** C#
* **Framework:** ASP.NET Core MVC
* **ORM:** Entity Framework Core (Migrações Code-First, evidenciado pela pasta `Migrations` e `PetContext.cs`)
* **Frontend:** Razor Pages (HTML, CSS), Views distribuídas.

## 📁 Estrutura do Projeto (MVC)

Conforme a estrutura do repositório, o projeto está dividido nas seguintes camadas principais:
* `Controllers/`: Contém os controladores `AnimalController` e `VeterinarioController`, responsáveis por gerenciar o fluxo de requisições do sistema.
* `Models/`: Contém as classes que representam as entidades de dados (`Animal.cs`, `Veterinario.cs`) e o contexto de conexão com o banco de dados (`PetContext.cs`).
* `Views/`: Contém as páginas visuais em Razor (`.cshtml`), organizadas em pastas separadas pelas entidades (`Animal/`, `Veterinario/`), contendo as respectivas páginas de `Create`, `Index`, `Edit`, `Details` e `Delete`.

## 🗄️ Modelagem de Dados

O sistema utiliza as seguintes entidades principais mapeadas para o banco de dados:

### Animal
```csharp
using System.ComponentModel.DataAnnotations;

namespace PetCrud.Models
{
    public class Animal
    {
        [Key]
        public int IdAnimal { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Raca { get; set; }
    }
}
```

### Veterinario
```csharp
using System.ComponentModel.DataAnnotations;

namespace PetCrud.Models
{
    public class Veterinario
    {
        [Key]
        public int IdVeterinario { get; set; }
        public string Nome { get; set; }
        public string CRMV { get; set; }
        public string Especialidade { get; set; }
        public string Telefone { get; set; }
        public char sexo { get; set; }
    }
}
```

## ⚙️ Como Executar

1. Clone este repositório:
   ```bash
   git clone https://github.com/leomacedo2/NOME_DO_SEU_REPOSITORIO.git
   ```
2. Abra a solução no **Visual Studio** ou navegue até a pasta do projeto via terminal.
3. Restaure os pacotes NuGet e atualize o banco de dados (Entity Framework):
   ```bash
   dotnet restore
   dotnet ef database update
   ```
4. Execute o projeto:
   ```bash
   dotnet run
   ```
5. Acesse no navegador o link gerado (geralmente `https://localhost:5001` ou `http://localhost:5000`).

## 👨‍💻 Autores

* **Desenvolvedor:** [Leonardo Macedo](https://github.com/leomacedo2)
* **Professor Orientador:** Wallace Oliveira

---
*Projeto acadêmico desenvolvido para fins educacionais.*
