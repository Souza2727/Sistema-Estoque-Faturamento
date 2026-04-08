# 📦 Sistema de Estoque e Faturamento

Projeto desenvolvido com Angular no frontend e ASP.NET Core no backend utilizando arquitetura de microsserviços.

## 🚀 Tecnologias

- Angular
- ASP.NET Core
- Entity Framework Core
- SQLite
- Swagger

## 🧱 Estrutura

### 🔹 estoque-service
Responsável por:
- Cadastro de produtos
- Listagem
- Atualização
- Exclusão
- Baixa de estoque

### 🔹 faturamento-service
Responsável por:
- Criação de notas fiscais
- Listagem de notas
- Consulta por ID
- Fechamento de nota fiscal

## 🔗 Integração

Ao fechar uma nota fiscal, o faturamento-service realiza uma chamada HTTP para o estoque-service para baixar o saldo dos produtos.

## 📌 Regra de negócio

- Nota inicia como **Aberta**
- Ao fechar:
  - Baixa o estoque
  - Muda status para **Fechada**

## ⚙️ Como rodar

### Estoque
