# ErzDb 🗄️⚡

**Eine extrem schlanke, abhängigkeitsfreie In-Memory-JSON-Datenbank für Vanilla JavaScript und C#.**

ErzDb entstand aus dem Bedarf heraus, kleine bis mittlere JSON-Datenmengen (z. B. für Infowände, Vereins-Anzeigetafeln, Konfigurationen oder lokale Web-Apps) schnell und lesbar zu filtern, zu sortieren und abzufragen – ganz ohne schwere Datenbank-Server, ORM-Overhead oder externe Bibliotheken.

---

## 💡 Warum ErzDb?

* **Zero Dependencies:** Reines Vanilla JS (ES6+) bzw. pures C# – kein `npm install`, kein Build-Prozess, kein Ballast.
* **Intuitive Abfragen:** SQL-ähnliche Filterung mit Wildcard-Unterstützung (`*`, `%`), benutzerdefinierten Filterfunktionen, Sortierung (`ASC` / `DESC`) sowie `offset` und `limit`.
* **Ultra-leichtgewichtig:** Perfekt für ressourcenschwache Systeme, Kiosk-Browser, Raspberry Pi oder schlanke Desktop-Tools.
* **Plattformübergreifend gedacht:** Gleiche Denkweise und Datenstruktur für Web-Frontends (JavaScript) und Backend-/Desktop-Anwendungen (C#).

---

## 🔍 Geplante API-Vorschau (JavaScript)

```javascript
// JSON-Dateien laden
await ErzDb.loadAll(["data/spieler.json", "data/spielplan.json"]);

// Daten gezielt abfragen
const aufstellung = ErzDb.query("spieler", {
  where: { team: "Heim*", aktiv: true },
  sort: ["nummer ASC"],
  limit: 11
});
```

---

## 🚧 Projektstatus

Dieses Repository befindet sich aktuell im Aufbau. Die bereinigten Quellcode-Dateien für **ErzDb (JavaScript)** und **ErzDb (C#)** sowie Praxisbeispiele folgen in Kürze.

---

## 📄 Lizenz & Autor

Entwickelt von **bitarbyter** (*Erzbyte* – schlanke Open-Source-Tools aus dem Erzgebirge).  
Veröffentlicht unter der **MIT-Lizenz** – frei nutzbar für private und kommerzielle Projekte.
