# Integração Tempo e Clima API

API HTTP em .NET 8 que integra APIs públicas de CEP e previsão do tempo, implementando boas práticas de resiliência, testes e documentação.

## 📖 Sobre o Projeto

Assim como Noé construiu a arca seguindo as instruções precisas de Deus para proteger sua família das intempéries, esta API foi construída seguindo padrões rigorosos para garantir resiliência e confiabilidade. Ela integra múltiplas fontes de dados (como Noé reuniu animais de diferentes espécies) e possui mecanismos de fallback para garantir que mesmo quando uma fonte falha, outra assume o lugar, garantindo continuidade do serviço.

## 🚀 Funcionalidades

### US01 - Consulta de CEP
Consulta de CEP com fallback automático entre BrasilAPI e ViaCEP, similar a como José interpretou os sonhos do Faraó usando múltiplas fontes de sabedoria para garantir a melhor interpretação.

**Endpoint:** `GET /cep/{zipCode}`

**Exemplo:**
```bash
curl -s http://localhost:5000/cep/01001000
```

**Resposta:**
```json
{
  "zipCode": "01001000",
  "street": "Praça da Sé",
  "district": "Sé",
  "city": "São Paulo",
  "state": "SP",
  "ibge": "3550308",
  "location": {
    "lat": -23.5507,
    "lon": -46.6334
  },
  "provider": "brasilapi"
}
```

### US02 - Persistir CEP
Persiste CEPs consultados em banco de dados em memória, como os discípulos guardavam os ensinamentos de Jesus em seus corações para consulta posterior.

**Endpoint:** `POST /cep`

**Exemplo:**
```bash
curl -s -X POST http://localhost:5000/cep \
  -H "Content-Type: application/json" \
  -d '{"zipCode":"01001000"}'
```

**Resposta:**
```json
{
  "id": 42,
  "zipCode": "01001000",
  "street": "Praça da Sé",
  "district": "Sé",
  "city": "São Paulo",
  "state": "SP",
  "ibge": "3550308",
  "location": {
    "lat": -23.5507,
    "lon": -46.6334
  },
  "provider": "brasilapi",
  "createdAtUtc": "2025-09-19T12:34:56Z"
}
```

### US03 - Clima Atual e Previsão
Consulta clima atual e previsão para os CEPs salvos, como Elias previa as chuvas observando os sinais no céu, mas aqui usando dados científicos precisos.

**Endpoint:** `GET /weather?days=3`

**Exemplo:**
```bash
curl -s "http://localhost:5000/weather?days=3"
```

**Resposta:**
```json
[
  {
    "sourceZipCodeId": 42,
    "location": {
      "lat": -23.5507,
      "lon": -46.6334,
      "city": "São Paulo",
      "state": "SP"
    },
    "current": {
      "temperatureC": 24.3,
      "humidity": 0.62,
      "apparentTemperatureC": 25.1,
      "observedAt": "2025-09-19T12:35:00Z"
    },
    "daily": [
      {
        "date": "2025-09-19",
        "tempMinC": 18.0,
        "tempMaxC": 27.0
      },
      {
        "date": "2025-09-20",
        "tempMinC": 19.0,
        "tempMaxC": 28.0
      },
      {
        "date": "2025-09-21",
        "tempMinC": 17.0,
        "tempMaxC": 26.0
      }
    ],
    "provider": "open-meteo"
  }
]
```

## 🛠️ Tecnologias

- **.NET 8** - Framework principal
- **Entity Framework Core** - ORM para acesso a dados
- **SQLite In-Memory** - Banco de dados em memória
- **Microsoft.Extensions.Http.Resilience** - Resiliência HTTP (retry, circuit breaker)
- **Swashbuckle** - Documentação OpenAPI/Swagger
- **xUnit** - Framework de testes
- **Moq** - Mocking para testes
- **Docker** - Containerização

## 📋 Pré-requisitos

- .NET 8 SDK
- Docker (opcional, mas recomendado)

## 🏃 Executando Localmente

### Sem Docker

```bash
cd src/IntegracaoTempoClima.Api
dotnet restore
dotnet run
```

A API estará disponível em `http://localhost:5000`

### Com Docker

```bash
docker-compose up --build
```

A API estará disponível em `http://localhost:5000`

## 🧪 Testes

Execute os testes com:

```bash
dotnet test
```

Os testes cobrem:
- Normalização e validação de CEP
- Fallback entre provedores
- Persistência de dados
- Mapeamento de respostas de clima
- Validações de parâmetros

## 📚 Documentação da API

Quando a aplicação estiver rodando, acesse:

- **Swagger UI:** `http://localhost:5000/swagger`

## 🔧 Configuração

As configurações estão em `appsettings.json`:

```json
{
  "ExternalApis": {
    "BrasilApi": {
      "BaseUrl": "https://brasilapi.com.br/api/cep/v2"
    },
    "ViaCep": {
      "BaseUrl": "https://viacep.com.br/ws"
    },
    "OpenMeteo": {
      "ForecastUrl": "https://api.open-meteo.com/v1/forecast",
      "GeocodingUrl": "https://geocoding-api.open-meteo.com/v1/search"
    }
  },
  "Cache": {
    "WeatherTtlMinutes": 10
  }
}
```

## 🛡️ Resiliência

A API implementa padrões de resiliência inspirados na perseverança de Jó, que manteve sua fé mesmo diante de adversidades:

- **Retry:** 3 tentativas com backoff exponencial
- **Circuit Breaker:** Abre após 50% de falhas em 10 segundos
- **Timeout:** 5 segundos por requisição
- **Fallback:** BrasilAPI → ViaCEP para CEPs

## 📊 Observabilidade

- **Logs estruturados** em formato JSON
- **Correlação de requisições** via `X-Correlation-Id`
- **Trace ID** em todas as respostas de erro (RFC 7807)

## ⚠️ Tratamento de Erros

Todos os erros seguem o padrão RFC 7807 (Problem Details):

```json
{
  "type": "https://errors.integracaotempoclima/invalid-cep",
  "title": "CEP inválido",
  "status": 400,
  "detail": "CEP deve conter 8 dígitos.",
  "traceId": "00-..."
}
```

## 🐳 Docker

### Build da imagem

```bash
docker build -t integracao-tempo-clima-api .
```

### Executar container

```bash
docker run -p 5000:8080 integracao-tempo-clima-api
```

### Docker Compose

```bash
docker-compose up
```

## 📝 Estrutura do Projeto

```
IntegracaoTempoClima/
├── src/
│   └── IntegracaoTempoClima.Api/
│       ├── Controllers/
│       ├── Models/
│       ├── Services/
│       ├── Infrastructure/
│       ├── Middleware/
│       └── Extensions/
├── tests/
│   └── IntegracaoTempoClima.Tests/
├── Dockerfile
├── docker-compose.yml
└── README.md
```

## 🔐 Segurança

- Validação de entrada em todos os endpoints
- Sanitização de dados de entrada
- Timeouts configurados para evitar ataques de negação de serviço

## 📈 Melhorias Futuras

- Autenticação e autorização
- Rate limiting
- Métricas com Prometheus
- Health checks
- Suporte a múltiplos bancos de dados

## 👥 Contribuindo

Contribuições são bem-vindas! Assim como os apóstolos trabalhavam juntos para espalhar o evangelho, trabalhamos juntos para melhorar este projeto.

## 📄 Licença

Este projeto é de código aberto e está disponível sob a licença MIT.

## 🙏 Agradecimentos

Assim como Paulo agradecia a Deus em todas as suas cartas, agradecemos a todos que contribuíram para este projeto.

---

**Desenvolvido com dedicação e seguindo as melhores práticas de desenvolvimento de software.**

