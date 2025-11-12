# Configuração do Banco de Dados SQLite

## ⚠️ IMPORTANTE: Banco Criado Automaticamente

O projeto utiliza **SQLite**, que é um banco de dados embutido. **Não é necessário executar scripts SQL manualmente!**

O banco de dados é criado automaticamente na primeira execução da aplicação, e os dados iniciais são populados automaticamente.

## Como Funciona

1. **Primeira Execução**: Quando você executar a aplicação pela primeira vez:
   - O arquivo `CalculadoraEVTC.db` será criado automaticamente na pasta raiz do projeto
   - A tabela `Cotacao` será criada automaticamente
   - Os 21 registros de exemplo serão inseridos automaticamente

2. **Execuções Subsequentes**: O banco já existirá e os dados não serão duplicados

## Visualizar o Banco de Dados (Opcional)

Se você quiser visualizar ou gerenciar o banco SQLite manualmente, pode usar uma das seguintes ferramentas:

### Opção 1: DB Browser for SQLite (Recomendado)

1. **Baixar**: https://sqlitebrowser.org/
2. **Instalar** o DB Browser for SQLite
3. **Abrir** o arquivo `CalculadoraEVTC.db` (será criado após a primeira execução)
4. Visualizar e gerenciar os dados

### Opção 2: SQLite Studio

1. **Baixar**: https://sqlitestudio.pl/
2. **Instalar** o SQLite Studio
3. **Conectar** ao arquivo `CalculadoraEVTC.db`

### Opção 3: Visual Studio Code

1. Instale a extensão **SQLite** no VS Code
2. Abra o arquivo `CalculadoraEVTC.db`
3. Visualize e edite os dados

### Opção 4: Linha de Comando

```bash
# Instalar sqlite3 (se não tiver)
# Windows: já vem com o Windows 10/11
# Linux: sudo apt-get install sqlite3
# macOS: já vem instalado

# Abrir o banco
sqlite3 CalculadoraEVTC.db

# Comandos úteis:
.tables          # Listar tabelas
.schema Cotacao  # Ver estrutura da tabela
SELECT * FROM Cotacao;  # Ver todos os dados
.quit            # Sair
```

## Executar o Script Manualmente (Opcional)

O script `CreateDatabase.sql` está disponível apenas para referência ou se você quiser criar o banco manualmente. **Normalmente não é necessário**, pois a aplicação faz isso automaticamente.

Para executar manualmente:

```bash
sqlite3 CalculadoraEVTC.db < Scripts/CreateDatabase.sql
```

Ou usando o DB Browser for SQLite:
1. Abra o DB Browser
2. Crie um novo banco de dados
3. Execute o script SQL

## Localização do Arquivo

O arquivo do banco de dados será criado em:
- **Pasta raiz do projeto**: `CalculadoraEVTC/CalculadoraEVTC.db`

## Resetar o Banco de Dados

Se precisar resetar o banco de dados:

1. **Pare a aplicação**
2. **Delete o arquivo** `CalculadoraEVTC.db`
3. **Execute a aplicação novamente** - o banco será recriado automaticamente

## Vantagens do SQLite

- ✅ Não requer instalação de servidor de banco de dados
- ✅ Banco de dados em um único arquivo
- ✅ Fácil de fazer backup (apenas copiar o arquivo .db)
- ✅ Ideal para desenvolvimento e testes
- ✅ Funciona em Windows, Linux e macOS

## Solução de Problemas

### Erro: "database is locked"
- Certifique-se de que a aplicação não está rodando
- Feche todas as ferramentas que possam estar usando o banco
- Tente novamente

### Banco não está sendo criado
- Verifique se a aplicação está executando sem erros
- Verifique as permissões de escrita na pasta do projeto
- Verifique os logs da aplicação

### Dados não aparecem
- Verifique se a aplicação executou completamente
- Verifique se não há erros no console
- Abra o banco com uma ferramenta SQLite para verificar os dados
