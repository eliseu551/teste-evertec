# Calculadora EVTC

API REST em C# (.NET 8) para cálculo de investimentos com indexador pós-fixado.

## Descrição

A Calculadora EVTC permite consultar o saldo atualizado de uma aplicação com indexador pós-fixado. A API recebe o valor investido, a data de aplicação e a data final, retornando o fator acumulado e o valor atualizado do investimento.

## Requisitos

- .NET 8.0 SDK ou superior
- Visual Studio 2022 ou superior (recomendado)

## Configuração do Banco de Dados

O projeto utiliza **SQLite**, que é um banco de dados embutido e não requer instalação adicional. O banco de dados é criado automaticamente na primeira execução da aplicação.

- O arquivo do banco (`CalculadoraEVTC.db`) será criado na pasta raiz do projeto
- Os dados iniciais são populados automaticamente na primeira execução
- Não é necessário executar scripts SQL manualmente

## Como Executar

### Usando Visual Studio

1. Abra o arquivo `CalculadoraEVTC.sln` no Visual Studio
2. Restaure os pacotes NuGet (o Visual Studio faz isso automaticamente)
3. Execute o projeto (F5 ou Ctrl+F5)
4. O banco de dados SQLite será criado automaticamente na primeira execução
5. Acesse o Swagger em `https://localhost:5001/swagger`

### Usando CLI do .NET

```bash
cd CalculadoraEVTC
dotnet restore
dotnet run
```

## Endpoints da API

### POST /api/calculadora/calcular

Calcula o fator acumulado e o valor atualizado de um investimento.

**Request Body:**
```json
{
  "valorAplicado": 10000.00,
  "dataAplicacao": "2025-01-13",
  "dataFinal": "2025-01-21",
  "indexador": "SQI"
}
```

**Response:**
```json
{
  "fatorAcumulado": 1.0004498200000000,
  "valorAtualizado": 10004.50,
  "mensagem": "Cálculo realizado com sucesso."
}
```

## Regras de Cálculo

1. **Fator Diário**: Calculado como `(1 + (taxa anual / 100))^(1/252)`, arredondado na 8ª casa decimal
2. **Fator Acumulado**: Produtório dos fatores diários do período, truncado na 16ª casa decimal
3. **Valor Atualizado**: `truncar(Valor Aplicado * Fator Acumulado; 8)`
4. **Primeiro Dia**: Não possui rentabilidade, iniciando apenas no dia posterior
5. **Dias Úteis**: Apenas dias úteis são considerados (exclui finais de semana)
6. **Taxa Diária**: Baseada na cotação do dia útil anterior

## Estrutura do Projeto

```
CalculadoraEVTC/
├── Controllers/
│   └── CalculadoraController.cs    # Endpoints da API
├── Data/
│   └── ApplicationDbContext.cs     # Contexto do Entity Framework
├── Models/
│   ├── Cotacao.cs                  # Modelo da tabela Cotacao
│   ├── CalculoRequest.cs           # Modelo de requisição
│   └── CalculoResponse.cs          # Modelo de resposta
├── Services/
│   ├── BusinessDayService.cs       # Serviço para dias úteis
│   ├── CalculoService.cs           # Serviço de cálculos
│   └── Interfaces                  # Interfaces dos serviços
├── Program.cs                       # Configuração da aplicação
└── appsettings.json                # Configurações
```

## Tecnologias Utilizadas

- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core 8.0
- SQLite
- Swagger/OpenAPI

## Exemplo de Uso

```bash
curl -X POST "https://localhost:5001/api/calculadora/calcular" \
  -H "Content-Type: application/json" \
  -d '{
    "valorAplicado": 10000.00,
    "dataAplicacao": "2025-01-13",
    "dataFinal": "2025-01-21",
    "indexador": "SQI"
  }'
```

## Observações

- O banco de dados SQLite é criado automaticamente na primeira execução
- Os dados iniciais são populados automaticamente
- O arquivo `CalculadoraEVTC.db` será criado na pasta raiz do projeto
- A API utiliza apenas dias úteis para os cálculos (exclui sábados e domingos)
- O primeiro dia da aplicação não possui rentabilidade

## Gerenciando o Banco SQLite

Se precisar visualizar ou gerenciar o banco SQLite manualmente, você pode usar:

- **DB Browser for SQLite** (https://sqlitebrowser.org/) - Ferramenta gráfica gratuita
- **SQLite Studio** (https://sqlitestudio.pl/) - Outra opção de ferramenta gráfica
- **Visual Studio Code** com extensão SQLite
- Linha de comando: `sqlite3 CalculadoraEVTC.db`

