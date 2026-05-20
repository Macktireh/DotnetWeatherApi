# Weather Forecasting API

A backend REST API that provides weather forecasts and location search capabilities. Built with ASP.NET Core 8, it acts as a proxy to a third-party weather data provider, giving your frontend applications a clean, consistent interface for weather data.

## What It Does

This API serves two main purposes:

1. **Location Search** — Users type a city or place name, and the API returns matching locations with coordinates, region, and country info. This powers autocomplete/search-as-you-type experiences in a frontend.

2. **Weather Forecast** — Given a location, the API returns a detailed weather forecast including:
   - **Current conditions**: temperature, wind speed/direction, humidity, UV index, visibility, cloud cover, "feels like" temperature, and a human-readable condition description with icon.
   - **Multi-day forecast** (up to 3 days by default): daily highs/lows, chance of rain or snow, total precipitation, and average humidity.
   - **Hourly breakdown**: hour-by-hour temperature, wind, precipitation probability, and conditions for each forecast day.
   - **Astronomy data**: sunrise, sunset, moonrise, moonset, and moon phase for each day.

## Key Features

- **Multi-language support** — Responses can be returned in different languages by passing a `lang` parameter (defaults to English).
- **Configurable forecast range** — Request 1 to 3 days of forecast data.
- **Metric and imperial units** — Response includes both Celsius/Fahrenheit, km/h and mph, mm and inches, so the frontend can display whichever the user prefers.
- **Swagger/OpenAPI documentation** — Interactive API docs available at `/swagger` for easy exploration and testing.
- **Docker-ready** — Ships with Dockerfile and docker-compose for one-command deployment.
- **Dev Container support** — Includes a `.devcontainer` configuration for instant development environments in VS Code or GitHub Codespaces.

## API Endpoints

### Search Locations

```
GET /api/search?q={query}&lang={language}
```

| Parameter | Required | Description |
|-----------|----------|-------------|
| `q` | Yes | Search query (city name, zip code, coordinates, etc.) |
| `lang` | No | Response language (default: `en`) |

**Returns:** A list of matching locations, each with an ID, name, region, country, latitude, longitude, and URL slug.

**Example:** `GET /api/search?q=Paris`

---

### Weather Forecast

```
GET /api/forecast?q={query}&days={days}&lang={language}
```

| Parameter | Required | Description |
|-----------|----------|-------------|
| `q` | Yes | Location query (city name, zip code, coordinates, etc.) |
| `days` | No | Number of forecast days, 1–3 (default: `3`) |
| `lang` | No | Response language (default: `en`) |

**Returns:** Current weather conditions, daily forecasts with hourly breakdowns, and astronomy data for the requested location.

**Example:** `GET /api/forecast?q=London&days=2`

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A free API key from [WeatherAPI.com](https://www.weatherapi.com/) (or compatible provider)

### 1. Clone the repository

```bash
git clone https://github.com/Macktireh/DotnetWeatherApi.git
cd DotnetWeatherApi
```

### 2. Configure environment variables

Copy the example file and fill in your credentials:

```bash
cp .env.example .env
```

Edit `.env` with your values:

```
WEATHER_API_URL=https://api.weatherapi.com/v1
WEATHER_API_KEY=your_api_key_here
```

### 3. Run the application

#### Option A: Without Docker

```bash
dotnet restore
dotnet run --project WeatherApi
```

The API will be available at `http://localhost:5000`.

#### Option B: With Docker Compose

```bash
docker-compose up --build
```

The API will be available at `http://localhost:8080`.

#### Option C: Docker only

```bash
docker run --name weatherapi -p 8080:8080 -p 8081:8081 --env-file .env macktireh/weatherapi:1.0
```

### 4. Explore the API

Open the Swagger UI to browse and test endpoints interactively:

- Local: [http://localhost:5000/swagger](http://localhost:5000/swagger)
- Docker: [http://localhost:8080/swagger](http://localhost:8080/swagger)

## Tech Stack

- **Runtime:** .NET 8 / ASP.NET Core
- **API style:** RESTful with JSON responses
- **Documentation:** Swagger / OpenAPI
- **Containerization:** Docker + Docker Compose
- **External data source:** WeatherAPI.com (configurable)

## Project Structure

```
DotnetWeatherApi/
├── WeatherApi/
│   ├── Controllers/       # API endpoint definitions
│   ├── Models/            # Data models (Weather, SearchLocation)
│   ├── Services/          # Business logic and external API calls
│   ├── Program.cs         # Application entry point and configuration
│   └── WeatherApi.csproj  # Project file
├── .devcontainer/         # Dev container configuration
├── docker-compose.yml     # Docker Compose setup
├── Dockerfile             # Container build instructions
└── .env.example           # Environment variable template
```

## License

See [LICENSE](LICENSE) for details.
