# Theatre Scheduler

- Plan Rehearsals for Groups

Dies ist ein einfaches Beispielprojekt, das eine Web‑API mit ASP.NET Core (C#) und SQLite bereitstellt sowie eine Blazor WebAssembly‑Clientanwendung für die Eingabe und Verwaltung aller relevanten Daten (Schauspieler, Szenen, Einsätze, Unverfügbarkeiten und Probelokal‑Unverfügbarkeiten).

## Backend (ASP.NET Core)

Das Backend befindet sich im Verzeichnis `TheatreSchedulerAPI` und verwendet Entity Framework Core mit SQLite. Die wichtigsten Dateien sind:

* **TheatreSchedulerAPI.csproj** – Projektdatei mit den NuGet‑Abhängigkeiten (`Microsoft.EntityFrameworkCore.Sqlite`).
* **Program.cs** – Startpunkt mit der Registrierung des Datenbankkontexts und der Controller.
* **Data/TheatreContext.cs** – DbContext‑Implementierung, die die SQLite‑Datei `theatre.db` verwendet.
* **Models/** – Modellklassen (Actor, Scene, SceneAssignment, Unavailability, VenueUnavailability, Role).
* **Controllers/ScheduleController.cs** – API‑Controller mit einer GET‑Methode `api/schedule/availableslots`, die mögliche Zeitfenster für ausgewählte Szenen ermittelt.

Um das Backend lokal auszuführen, installiere das .NET SDK (>= 8.0), wechsle in das Verzeichnis `TheatreSchedulerAPI` und führe `dotnet run` aus. Die API ist dann unter `http://localhost:5000` erreichbar.

> Beachte: Die Datenbank und Tabellen müssen über EF‑Core‑Migrationen erstellt werden (`dotnet ef migrations add InitialCreate` und `dotnet ef database update`). Die Beispieldaten müssen durch eigene Seeding‑Logik eingefügt werden.

## Frontend (Blazor WebAssembly)

Das Frontend befindet sich im Verzeichnis `TheatreSchedulerBlazorClient`. Es handelt sich um eine Blazor‑WebAssembly‑Anwendung, die mithilfe der .NET‑Komponenten auf dem Client ausgeführt wird. Die Anwendung ermöglicht es dir, sämtliche Daten des Probenplans bequem zu erfassen:

* **Schauspieler** – Hinzufügen und Auflisten von Schauspielern.
* **Szenen** – Anlegen neuer Szenen und Zuweisen von Schauspielern inklusive Anzahl der Einsätze pro Szene.
* **Unverfügbarkeiten von Schauspielern** – Erfassen von Zeiträumen, in denen einzelne Schauspieler nicht proben können.
* **Probelokal‑Unverfügbarkeiten** – Hinterlegen von Zeiträumen, in denen das Probelokal nicht zur Verfügung steht.

### Ausführen des Frontends

Um das Frontend zu starten, benötigst du ebenfalls das .NET SDK (>= 8.0). Wechsle in das Verzeichnis `TheatreSchedulerBlazorClient` und führe den Befehl `dotnet run` aus. Dadurch wird ein Entwicklungsserver gestartet (standardmäßig unter `http://localhost:5002`), der die Blazor‑WebApp bedient. Im Browser kannst du dann die verschiedenen Seiten über die Navigation erreichen.

Die Blazor‑Anwendung ist so konfiguriert, dass sie HTTP‑Anfragen an das Backend unter `http://localhost:5000` stellt. Stelle daher sicher, dass die API vor dem Start des Clients läuft. Falls du die URL anpassen möchtest, ändere sie in `TheatreSchedulerBlazorClient/Program.cs` in der Registrierung des `HttpClient`.

Dieses Projekt ist als Basis gedacht und kann bei Bedarf um weitere Funktionen wie automatisches Planen, Google‑Calendar‑Synchronisation oder Authentifizierung erweitert werden.
