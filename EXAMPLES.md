# Exemplos de Uso da API

## Consulta de CEP (US01)

### CEP com hífen
```bash
curl -X GET "http://localhost:5000/cep/01001-000"
```

### CEP sem hífen
```bash
curl -X GET "http://localhost:5000/cep/01001000"
```

### Resposta de sucesso (200)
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

### Erro - CEP inválido (400)
```bash
curl -X GET "http://localhost:5000/cep/123"
```

```json
{
  "type": "https://errors.integracaotempoclima/invalid-cep",
  "title": "CEP inválido",
  "status": 400,
  "detail": "CEP deve conter 8 dígitos.",
  "traceId": "00-..."
}
```

### Erro - CEP não encontrado (404)
```bash
curl -X GET "http://localhost:5000/cep/99999999"
```

```json
{
  "type": "https://errors.integracaotempoclima/cep-not-found",
  "title": "CEP não encontrado",
  "status": 404,
  "detail": "CEP 99999999 não encontrado em nenhum provedor.",
  "traceId": "00-..."
}
```

## Persistir CEP (US02)

### Salvar CEP
```bash
curl -X POST "http://localhost:5000/cep" \
  -H "Content-Type: application/json" \
  -d '{"zipCode":"01001000"}'
```

### Resposta de sucesso (201)
```json
{
  "id": 1,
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

### Erro - CEP duplicado (400)
```bash
curl -X POST "http://localhost:5000/cep" \
  -H "Content-Type: application/json" \
  -d '{"zipCode":"01001000"}'
```

```json
{
  "type": "https://errors.integracaotempoclima/duplicate-cep",
  "title": "CEP duplicado",
  "status": 400,
  "detail": "CEP 01001000 já está persistido.",
  "traceId": "00-..."
}
```

## Consulta de Clima (US03)

### Clima para 3 dias (padrão)
```bash
curl -X GET "http://localhost:5000/weather?days=3"
```

### Clima para 7 dias
```bash
curl -X GET "http://localhost:5000/weather?days=7"
```

### Resposta de sucesso (200)
```json
[
  {
    "sourceZipCodeId": 1,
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

### Erro - Nenhum CEP salvo (404)
```bash
curl -X GET "http://localhost:5000/weather?days=3"
```

```json
{
  "type": "https://errors.integracaotempoclima/no-saved-cep",
  "title": "Nenhum CEP salvo",
  "status": 404,
  "detail": "Nenhum CEP salvo encontrado. Por favor, persista pelo menos um CEP antes de consultar o clima.",
  "traceId": "00-..."
}
```

### Erro - Parâmetro days inválido (400)
```bash
curl -X GET "http://localhost:5000/weather?days=10"
```

```json
{
  "type": "https://errors.integracaotempoclima/invalid-days",
  "title": "Parâmetro inválido",
  "status": 400,
  "detail": "O parâmetro 'days' deve estar entre 1 e 7.",
  "traceId": "00-..."
}
```

## Fluxo Completo

1. Consultar CEP:
```bash
curl -X GET "http://localhost:5000/cep/01001000"
```

2. Persistir CEP:
```bash
curl -X POST "http://localhost:5000/cep" \
  -H "Content-Type: application/json" \
  -d '{"zipCode":"01001000"}'
```

3. Consultar clima:
```bash
curl -X GET "http://localhost:5000/weather?days=3"
```

## Headers de Resposta

Todas as respostas incluem o header `X-Correlation-Id` para rastreamento:

```bash
curl -v -X GET "http://localhost:5000/cep/01001000"
```

```
< HTTP/1.1 200 OK
< X-Correlation-Id: 00-abc123-def456-01
```

