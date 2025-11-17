# Sistema de Gerenciamento de Restaurante

Sistema completo para gerenciamento de pedidos em restaurantes, com suporte a diferentes perfis de usuário (garçom, cozinha, bar e administração).

## Pré-requisitos

- .NET 9.0 ou superior
- Node.js 16.x ou superior
- PostgreSQL 16 ou superior (Entity Framework Core)
- Visual Studio 2022 ou VS Code

## Instalação

1. **Clonar o repositório**
   ```bash
   git clone https://github.com/JoaoG23/Sistema-restaurante-CShape.git
   cd Sistema-restaurante-CShape
   ```

2. **Configurar o banco de dados**
   ```bash
   # Instalar o Entity Framework Core globalmente (caso ainda não tenha)
   dotnet tool install --global dotnet-ef
   
   # Aplicar as migrações do banco de dados
   dotnet ef database update
   ```

3. **Instalar dependências do frontend**
   ```bash
   cd View
   npm install
   ```

## Como executar

### Backend (API)
```bash
# Na raiz do projeto
cd Sistema-Restaurante
dotnet run
```

### Frontend (Aplicação React)
```bash
# Na pasta View
cd View
npm run dev
```

A aplicação estará disponível em:
- API: `http://localhost:5070`
- Frontend: `http://localhost:5173`

## Como usar a API

A API segue o padrão RESTful e requer autenticação via JWT. Abaixo estão os principais endpoints disponíveis:

### Autenticação
- `POST /api/Autenticacao/login` - Realiza o login e retorna um token JWT

### Usuários
- `GET /api/Usuarios` - Lista todos os usuários (requer autenticação)
- `POST /api/Usuarios` - Cria um novo usuário
- `GET /api/Usuarios/{id}` - Obtém um usuário específico
- `PUT /api/Usuarios/{id}` - Atualiza um usuário existente
- `DELETE /api/Usuarios/{id}` - Remove um usuário

### Pedidos
- `GET /api/Pedidos` - Lista todos os pedidos finalizados
- `POST /api/Pedidos` - Cria um novo pedido
- `GET /api/Pedidos/cozinha` - Lista pedidos do tipo "Prato" (para cozinha)
- `PUT /api/Pedidos/cozinha/{id}/status` - Atualiza status de pedido da cozinha
- `GET /api/Pedidos/copa` - Lista pedidos do tipo "Bebida" (para o bar)
- `PUT /api/Pedidos/copa/{id}/status` - Atualiza status de pedido do bar

## 🚀 Testando a API com Postman

O projeto inclui um arquivo `collection_postman.json` com todos os endpoints configurados para facilitar os testes da API.

### Como importar a collection no Postman

1. **Baixe o Postman** (caso ainda não tenha instalado):
   - Acesse [Postman Download](https://www.postman.com/downloads/)
   - Siga as instruções de instalação para o seu sistema operacional

2. **Importe a collection**:
   - Abra o Postman
   - Clique em "Import" no canto superior esquerdo
   - Selecione a opção "Upload Files"
   - Navegue até a pasta do projeto e selecione o arquivo `collection_postman.json`
   - Clique em "Import"

3. **Configurando as variáveis de ambiente (opcional)**:
   - A collection já vem com uma variável `endpoint` configurada para `http://localhost:5070`
   - Se sua API estiver rodando em uma porta diferente, você pode atualizar esta variável:
     1. Clique em "Environments" no painel esquerdo
     2. Selecione "Globals"
     3. Atualize o valor da variável `endpoint` conforme necessário

4. **Testando os endpoints**:
   - Expanda a collection "Sistema Restaurante C#"
   - Selecione qualquer requisição
   - O token JWT será automaticamente incluído nas requisições que necessitam de autenticação
   - Basta clicar em "Send" para testar cada endpoint

## Estrutura do Projeto

```
Sistema-restaurante-CShape/
├── Controllers/       # Controladores da API
├── Data/              # Contexto do banco de dados e configurações
├── Dtos/              # Objetos de transferência de dados
├── Enums/             # Enumeradores do sistema
├── Models/            # Modelos de domínio
├── Services/          # Lógica de negócios e serviços
└── View/              # Frontend React
    ├── src/
    │   ├── components/  # Componentes reutilizáveis
    │   ├── pages/       # Páginas da aplicação
    │   ├── services/    # Serviços de API
    │   └── ...
    └── package.json
```

## 🔄 Fluxo de Uso

### 1. Login como Garçom
- Acesse a aplicação em `http://localhost:5173`
- Faça login com as credenciais de garçom
![alt text](./Assets/image.png)

- Você será redirecionado para a tela de listagem de pedidos
![alt text](./Assets/image-1.png)

### 2. Criar um Novo Pedido
- Clique no botão "Novo Pedido"
- Preencha os campos obrigatórios:
  - Nome do Cliente
  - Número da Mesa
  - Tipo de Pedido (Prato ou Bebida)
  - Profissional Responsável (Cozinheiro ou Barman, conforme o tipo)
  - Itens do pedido
- Clique em "Salvar Pedido"
![alt text](./Assets/image-2.png)

### 3. Visualização por Perfil
- **Cozinheiro**:
  - Visualiza apenas pedidos do tipo "Prato"
  - Atualiza o status do pedido (Em preparo, Pronto, Entregue)

- **Barman**:
  - Visualiza apenas pedidos do tipo "Bebida"
  - Atualiza o status do pedido (Em preparo, Pronto, Entregue)

  ![alt text](./Assets/image-3.png)

- **Garçom**:
  - Visualiza todos os pedidos tipo "Entregue"
  - Pode criar novos pedidos

![alt text](./Assets/image-4.png)

### 4. Atualização de Status
- Cada profissional pode atualizar o status dos pedidos de sua responsabilidade

## 🔐 Autenticação

A autenticação é feita via JWT. Inclua o token nas requisições no header:
```
Authorization: Bearer {seu_token_jwt}
```

## Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## Observações

- O sistema ficou faltando algumas funcionalidade como cardápio devido alguma limitação do tempo do desenvolvedor. Qualquer dúvida ou sugestão, entre em contato com o desenvolvedor.