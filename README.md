# Gerenciador de Tarefas - Teste Estágio Backend .NET

Esse projeto é uma API Web feita em .NET 8 usando Minimal API para gerenciar tarefas.  
A ideia é simples: criar, listar, concluir e deletar tarefas de forma rápida e prática, sem banco de dados — tudo fica salvo só enquanto a aplicação está rodando.

## Funcionalidades

-  Criar uma nova tarefa (`POST /tarefas`)
-  Listar todas as tarefas não deletadas (`GET /tarefas`)
-  Marcar tarefa como concluída (`PUT /tarefas/{id}/concluir`)
-  Deletar tarefa (`DELETE /tarefas/{id}`)

## Como rodar

1. Instale o [.NET 8 SDK](https://dotnet.microsoft.com/download) (ou superior).
2. Clone este repositório para o seu computador.
3. No terminal, dentro da pasta do projeto, rode:

```bash
dotnet run
```

4. A API vai iniciar e você vai ver no terminal o endereço para acessar, algo como:  
`http://localhost:5000` ou `http://localhost:xxxx`

---

## O que entendi sobre a linguagem C# e o .NET

Antes desse teste eu nunca tinha usado C# ou .NET, então tudo foi novidade para mim.  
O **C#** é uma linguagem de programação bem organizada, você precisa dizer o tipo de cada variável e é orientada a objetos. Ela é muito usada para criar APIs, sistemas web, aplicações desktop e até jogos.

O **.NET** é a plataforma que roda o C#. Ele já traz várias ferramentas e bibliotecas prontas, além de um servidor web embutido que permite rodar a API sem instalar nada extra.

O que aprendi nesse projeto:
- O C# exige definir o tipo de variáveis e propriedades, o que ajuda a evitar erros.
- O .NET já vem com um servidor próprio para rodar a API localmente.
- O Minimal API deixa o código mais curto e fácil de entender.
- Os métodos HTTP funcionam de forma parecida com outras linguagens que já conheço.

---

## No Minimal API:
- Não preciso criar Controllers.
- A configuração inicial é básica, então o projeto começa mais rápido.
- Bom para APIs pequenas ou para aprender a linguagem.
- Para rodar uso: app.Run().

Escolhi usar o Minimal API nesse teste porque era algo que nunca havia utilizado e ele é rápido de implementar, fácil de entender e atende perfeitamente o que foi pedido.

---

## Dificuldades e como resolvi

- Nunca tinha usado C# ou .NET então pesquisei a documentação oficial e exemplos no GitHub para entender como a linguagem funciona.
- Entendi que o Minimal API é mais simples e melhor para projetos com prazo curto.
-  Usei o Postman para enviar requisições HTTP e testar todas as rotas.

---
