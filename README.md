# Mission 10 – Bowling League

ASP.NET API + React app that lists Marlins and Sharks bowlers from the Bowling League database.

## Requirements

- .NET 10 SDK
- Node.js (for the React app)
- `BowlingLeague.sqlite` in this folder (same folder as `BowlingAPI`)

## Run the app

1. **Start the API** (from this folder):
   ```bash
   cd BowlingAPI
   dotnet run
   ```
   API runs at **http://localhost:5102**

2. **Start the React app** (in a second terminal):
   ```bash
   cd bowling-app
   npm install
   npm run dev
   ```
   App runs at **http://localhost:5173**

3. Open http://localhost:5173 in your browser. The table shows only **Marlins** and **Sharks** bowlers (name, team, address, city, state, zip, phone).

## Project layout

- **BowlingAPI/** – ASP.NET Core Web API, EF Core + SQLite, `GET /api/bowlers`
- **bowling-app/** – Vite + React: `Heading` and `BowlerTable` in `App`
