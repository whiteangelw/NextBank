🏦 NextBank
O NextBank é um simulador de sistema bancário desenvolvido em C# via Console Application. O foco principal deste projeto é demonstrar a aplicação de Clean Architecture, SOLID e Design Patterns em um cenário de backend robusto e escalável.

🚀 O Desafio
O objetivo foi criar um sistema que simule operações bancárias reais, com distinção entre níveis de acesso (Admin e Cliente), garantindo a integridade dos dados e a segurança das transações.

🛠️ Tecnologias Utilizadas
Linguagem: C# 12

Framework: .NET 8

Arquitetura: Clean Architecture (Domain, Application, Infrastructure, Presentation)

Persistência: JSON Files (Simulando um banco de dados NoSQL)

Segurança: Hashing de senhas (SHA-256/BCrypt) e RBAC (Role-Based Access Control)

🏗️ Arquitetura e Padrões de Projeto
O projeto foi estruturado seguindo os princípios de separação de responsabilidades:

Domain Driven Design (Simplificado): Entidades ricas e auto-validadas.

Repository Pattern: Abstração da camada de dados para facilitar testes e trocas de tecnologia.

Dependency Injection: Uso do container nativo do .NET para desacoplamento.

Encapsulamento Avançado: Uso de IReadOnlyCollection e modificadores de acesso restritos (private set, init) para proteger o estado das entidades.

✨ Funcionalidades
👥 Perfis de Acesso
Administrador:

Criar novas contas de clientes.

Listar todos os usuários cadastrados.

Visualizar o saldo total e auditoria do banco.

Cliente:

Autenticação segura.

Consulta de saldo e extrato detalhado.

Realização de depósitos e saques com validação de saldo.

🔐 Segurança
Diferenciação de telas baseada nas permissões do usuário logado.

Senhas nunca são armazenadas em texto plano.

## 📂 Estrutura do Projeto

```text
🏦 SimpleBankSystem
├── 📁 src
│   ├── 📁 SimpleBank.Domain (Entidades, Interfaces e Exceções de negócio)
│   │   ├── 📁 Entities (User, Account, Transaction)
│   │   ├── 📁 Enums (UserRole: Admin, Customer)
│   │   ├── 📁 Interfaces (IRepository, IAuthService, IAccountRepository)
│   │   └── 📁 Exceptions (DomainException, InsufficientFundsException)
│   │
│   ├── 📁 SimpleBank.Application (Casos de Uso/Serviços: Saque, Depósito, Login)
│   │   ├── 📁 Services (AccountService, AuthService, BankService)
│   │   └── 📁 DTOs (LoginRequest, AccountSummary)
│   │
│   ├── 📁 SimpleBank.Infrastructure (Dados e Persistência)
│   │   ├── 📁 Repositories (JsonUserRepository, InMemoryAccountRepository)
│   │   └── 📁 Security (PasswordHasher)
│   │
│   └── 📁 SimpleBank.Presentation (Console App - Interface do Usuário)
│       ├── 📁 UI (MenuHandler, ConsoleUtils)
│       └── Program.cs (Ponto de entrada/Configuração do DI)
└── SimpleBank.sln

⚙️ Como Executar


