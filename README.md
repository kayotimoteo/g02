### API de Débitos Tributários

Stack sugerida:
- .NET 10
- ASP.NET Core Web API
- Domínio rico (Rich Domain Model)
- Persistência usando o SqLite ou qualquer banco de sua escolha.
- Opcional: xUnit para 1 teste

#### Contexto do problema:
Você precisa criar uma API simples para registrar contribuintes e seus débitos tributários.

#### Entidades:
##### Contribuinte
- Id - uuid
- Nome - varchar(100)
- CpfCnpj - varchar(14)
- DataCriacao - datetime
##### Debito
- Id - uuid
- ContribuinteId - uuid
- Valor - decimal
- DataVencimento - datetime
- DataPagamento - datetime
- DataCriacao - datetime

#### Requisitos obrigatórios:
Criar endpoint para cadastrar contribuinte
POST /api/contribuintes
Regras:
nome obrigatório;
cpf/cnpj obrigatório;
cpf/cnpj deve ser único;




1 - Criar endpoint para cadastrar débito:

POST /api/debitos

Regras:
- Contribuinte deve existir
- Valor deve ser maior que zero
- Data de vencimento obrigatória

2 - Criar endpoint de resumo do contribuinte

GET /api/contribuintes/{id}

Retorno esperado:
- Id do contribuinte
- Nome
- Quantidade total de débitos
- Total em aberto
- Quantidade de débitos vencidos
- Total vencido

3 - Tratar erros básicos corretamente
Exemplos:
- 400 para dados inválidos
- 204 para contribuinte inexistente
- 201 para criação com sucesso

4 - Bônus:
- 1 teste unitário
- log simples
