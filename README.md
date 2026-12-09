# TarefaSada

API de gestão de tarefas para o desafio .NET SADA.
Usa .NET 10, Entity Framework Core InMemory, Swagger e xUnit.
Os modelos e DTOs são classes com propriedades `{ get; set; }`.

## Executar

Instale o [SDK .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).
Na pasta do projeto, execute:

```bash
dotnet run --project src/TarefaSada --launch-profile http
```

Abra http://localhost:5080/swagger para testar as rotas.
Não é necessário configurar um banco. Os dados ficam em memória e são apagados ao encerrar a API.

## Documentação da API

O Swagger fica em http://localhost:5080/swagger, com a API em execução no perfil `http`.
Ele descreve as 5 operações, os filtros, os campos obrigatórios, os status HTTP e exemplos de entrada e saída.
Abra uma operação e clique em **Try it out** para testá-la.

A descrição está no arquivo `src/TarefaSada/wwwroot/swagger/tarefas.json`, disponível também em
http://localhost:5080/swagger/tarefas.json. Ao alterar o contrato da API, atualize esse arquivo.

## Testes

```bash
dotnet test TarefaSada.sln
```

São 5 testes na camada de serviço: criar, listar com filtros, buscar por código, editar e excluir.
O GitHub Actions também compila e testa o projeto.

## Rotas

| Método | Rota | Função |
| --- | --- | --- |
| POST | `/api/tarefas` | Criar tarefa. |
| GET | `/api/tarefas` | Listar e filtrar tarefas. |
| GET | `/api/tarefas/{id}` | Buscar pelo código. |
| PUT | `/api/tarefas/{id}` | Editar tarefa. |
| DELETE | `/api/tarefas/{id}` | Excluir tarefa. |

Exemplo de corpo para criar ou editar:

```json
{
  "titulo": "Tarefa 1",
  "descricao": "Revisar o projeto",
  "dataVencimento": "2026-12-20",
  "status": "Pendente"
}
```

- O título é obrigatório e aceita até 150 caracteres.
- A descrição é opcional e aceita até 2000 caracteres.
- O vencimento é opcional e usa o formato `yyyy-MM-dd`.
- Os status são `Pendente`, `EmProgresso` e `Concluida`. O padrão é `Pendente`.
- O EF Core gera um código inteiro (`int`) para cada tarefa criada, como `1`, `2` e `3`.
- O PUT substitui todos os campos editáveis: descrição e data omitidas ficam nulas; status omitido fica Pendente.

Os filtros podem ser usados juntos:

```http
GET /api/tarefas?status=Pendente&dataVencimento=2026-12-20&busca=tarefa
```

A data é comparada pelo dia exato. A busca procura no título e na descrição, sem diferenciar
maiúsculas e minúsculas. A lista é ordenada por vencimento e título, com tarefas sem data no final.
O arquivo `src/TarefaSada/TarefaSada.http` contém exemplos de requisições.

## Estrutura

- `Controllers`: recebe requisições e devolve as respostas HTTP.
- `Services`: coordena as operações e prepara os dados de resposta.
- `Repositories`: consulta e salva as tarefas pelo EF Core.
- `DTOs`: define os dados de entrada, saída e filtros. A validação de entrada usa Data Annotations.
- `Models`: contém a entidade Tarefa.
- `Data`: contém o DbContext.
- `Program.cs`: configura a API, o Swagger, as dependências e o tratamento de erros.

Usei camadas em um único projeto para separar as responsabilidades sem aumentar a estrutura.
O controller recebe `ITarefaService`, e o serviço recebe `ITarefaRepository` por injeção de dependência.
Isso aplica responsabilidade única e inversão de dependência do SOLID.

As respostas usam `200` para consultas e edição, `201` para criação e `204` para exclusão.
Dados inválidos retornam `400`, e uma tarefa inexistente retorna `404`.
Erros inesperados são registrados pelo ASP.NET Core e retornam `500` com uma mensagem genérica.
O serviço também registra as operações no console usando `ILogger`.

Repositório: https://github.com/RFelipeCode/TarefaSada
