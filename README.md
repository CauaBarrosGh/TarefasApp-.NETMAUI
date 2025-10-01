# TarefasApp

Este é um projeto desenvolvido como parte do **Trabalho Prático 02** da disciplina, utilizando **.NET MAUI** para criar uma aplicação de lista de tarefas simples com funcionalidades completas de navegação e edição.

## 📝 Descrição do Projeto

A aplicação **TarefasApp** permite que o usuário visualize, adicione, edite e exclua tarefas de forma simples e intuitiva. O foco do projeto é explorar os recursos de navegação hierárquica e modais no .NET MAUI.

## 🔧 Funcionalidades Implementadas

- Página inicial com **lista de tarefas** exibidas usando `ListView` ou `CollectionView`
  - Cada item mostra o **título** e uma **descrição breve**
- Navegação hierárquica:
  - Ao tocar em uma tarefa, o app navega para a **página de detalhes**
- Página de detalhes da tarefa com:
  - **Título**
  - **Descrição completa**
  - **Data de criação**
  - **Prioridade**
  - Botão **Editar**: abre um **modal** para editar os detalhes da tarefa
  - Botão **Excluir**: exibe um **diálogo de confirmação** antes de remover a tarefa
- Página de adição de tarefas:
  - Acessível por meio de um botão **"Adicionar"** na página inicial
  - Abre um **modal** para inserir:
    - Título
    - Descrição
    - Data de criação
    - Prioridade
- Uso de **passagem de dados entre páginas** para:
  - Preencher automaticamente os dados nos detalhes da tarefa
  - Atualizar os campos nos modais de edição e criação

## 💡 Tecnologias Utilizadas

- [.NET MAUI](https://learn.microsoft.com/pt-br/dotnet/maui/)
- C#
- XAML para interfaces

## 🎯 Objetivos do Projeto

- Praticar o uso de navegação hierárquica no .NET MAUI
- Implementar modais para edição e adição de dados
- Trabalhar com passagem de dados entre páginas
- Garantir uma **UI amigável** e uma **experiência fluida de navegação**
