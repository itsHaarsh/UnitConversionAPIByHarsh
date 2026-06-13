# UnitFlow — Unit Conversion App

A full-stack unit conversion application built with **ASP.NET Core 10** (REST API) and **React + Vite** (frontend).

Supports 7 conversion categories with 50+ units, live formula display, and a clean dark UI.

---

## Tech Stack

| Layer    | Technology                          |
|----------|-------------------------------------|
| Backend  | ASP.NET Core 10, Swagger / OpenAPI  |
| Frontend | React 19, Vite, Framer Motion       |
| HTTP     | Axios (with Vite dev proxy)         |

---

## Supported Categories

| Category     | Example Units                                   |
|--------------|-------------------------------------------------|
| Length       | meter, kilometer, mile, foot, inch, ...         |
| Weight/Mass  | kilogram, pound, ounce, stone, ...              |
| Temperature  | Celsius, Fahrenheit, Kelvin                     |
| Area         | square meter, acre, hectare, ...                |
| Volume       | liter, gallon, cup, fluid ounce, ...            |
| Speed        | m/s, km/h, mph, knot, ...                       |
| Data Storage | byte, KB, MB, GB, TB                            |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

---

## Running Locally

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/unitflow.git
cd unitflow
```

### 2. Start the API

```bash
cd UnitConversion.API
dotnet run
```

API runs at: `http://localhost:5055`  
Swagger UI: `http://localhost:5055/swagger`

### 3. Start the Frontend

Open a **second terminal** from the repo root:

```bash
cd unit-conversion-ui
npm install
npm run dev
```

Frontend runs at: `http://localhost:5173`

> The Vite dev server proxies `/api/*` requests to the API automatically — no CORS issues.

---

## API Reference

### `GET /api/conversions/categories`
Returns all supported categories and their units.

**Response:**
```json
[
  {
    "key": "length",
    "name": "Length",
    "units": [
      { "key": "meter", "name": "Meter", "symbol": "m" },
      { "key": "kilometer", "name": "Kilometer", "symbol": "km" }
    ]
  }
]
```

---

### `POST /api/conversions/convert`
Converts a value between two units.

**Request body:**
```json
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "value": 10
}
```

**Response:**
```json
{
  "category": "Length",
  "fromUnit": "Meter (m)",
  "toUnit": "Foot (ft)",
  "inputValue": 10,
  "outputValue": 32.8083989501,
  "formula": "10 m × 1 ÷ 0.3048 = 32.808... ft"
}
```

---

## Project Structure

```
unitflow/
├── UnitConversion.API/
│   ├── Controllers/
│   │   └── ConversionsController.cs   # GET /categories, POST /convert
│   ├── Models/
│   │   ├── ConversionRequest.cs
│   │   ├── ConversionResult.cs
│   │   └── UnitInfo.cs
│   ├── Services/
│   │   ├── IConversionService.cs
│   │   └── ConversionService.cs       # Conversion logic + unit definitions
│   ├── Properties/
│   │   └── launchSettings.json
│   └── Program.cs
├── unit-conversion-ui/
│   └── src/
│       ├── App.jsx                    # Main UI — category picker, converter, results
│       ├── App.css                    # Dark glassmorphism theme
│       ├── api.js                     # Axios API client
│       └── main.jsx
├── UnitConversion.slnx
└── README.md
```

---

## Design Decisions

- **Single repository** — frontend and backend are co-deployed and co-developed; keeping them together simplifies PRs, CI/CD, and onboarding.
- **Factor-based conversion** — all units store a factor relative to a base unit. Converting A → B is `value × factorA ÷ factorB`. Temperature is handled separately due to its non-linear offset formulas.
- **Interface-driven service** — `IConversionService` is injected into the controller, making the conversion logic independently testable and swappable.
- **Vite proxy** — in development, Vite proxies `/api` to the .NET backend, so no CORS configuration is needed in production builds.
