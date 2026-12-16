# ErzDb

Kompakte JSON-Sammlungen für Anzeigetafeln, Infowände oder Programm-Einstellungen lassen sich direkt im Arbeitsspeicher ohne Datenbank-Server oder fremde Pakete filtern, sortieren und abfragen.

## Warum ErzDb?

* **Ohne Fremdpakete:** Nutzt pures ES6-JavaScript bzw. .NET (`System.Text.Json`) ganz ohne Paketmanager oder Build-Tools.
* **Vielseitige Abfragen:** Unterstützt Wildcards (`*`, `%`), eigene Filter-Callbacks, natürliche Zahlensortierung sowie `offset` und `limit`.
* **Sparsam:** Ideal für Mini-PCs, Kiosk-Systeme, ältere Browser oder schlanke Desktop-Werkzeuge.
* **Einheitlicher Aufbau:** Identische JSON-Struktur und Abfragelogik für Browser-Oberflächen und .NET-Anwendungen.

## Schnellstart (JavaScript)

```html
<script src="ErzDb.js"></script>
```

```javascript
await ErzDb.loadAll(["data/kader.json"]);
const auswahl = ErzDb.query("kader", {
  where: { verein: "Aue*", aktiv: true },
  sort: ["nummer ASC"],
  limit: 11
});
```

### JavaScript-Funktionen

* **`loadJson(name, path)`** / **`loadAll(paths)`** – Lädt einzelne oder mehrere JSON-Dateien asynchron in den Speicher.
* **`set(name, data)`** / **`get(name)`** – Schreibt oder liest komplette Datensammlungen.
* **`find(name, fn)`** / **`filter(name, fn)`** / **`count(name, where)`** – Sucht und zählt passende Datensätze.
* **`insert(name, item)`** / **`update(name, fn, patch)`** / **`remove(name, fn)`** – Bearbeitet Einträge direkt im Speicher.
* **`query(name, options)`** – Kombiniert `where` (Platzhalter & Callbacks), `sort` (`ASC`/`DESC`), `offset` und `limit`.

## Schnellstart (C# / .NET)

Einfach `ErzDb.cs` und `ErzDb.Query.cs` ins eigene .NET-Projekt kopieren (kein NuGet-Paket nötig):

```csharp
var db = new ErzDb();
await db.LoadAllAsync(["data/kader.json"]);
var auswahl = db.Query("kader", new QueryOptions {
    Where = new() { ["verein"] = "Aue*", ["aktiv"] = "true" },
    Sort = ["nummer ASC"], Limit = 11
});
```

### C#-Funktionen

* **`LoadJsonAsync` / `LoadAllAsync` / `SaveJsonAsync`** – Lädt und speichert JSON-Arrays asynchron; **`LoadAsAsync<T>` / `SaveAsAsync<T>`** für eigene Klassen.
* **`Set` / `Get` / `Find` / `Filter` / `Count` / `Insert` / `Update` / `Remove` / `Query`** – Identischer Funktionsumfang wie in JavaScript.
* **`ToDataTable` / `FromDataTable` / `SwapRows`** – Wandelt Sammlungen verlustfrei in `DataTable` (reine String-Spalten) für UI-Grids um und tauscht Zeilen unter Erhalt der ID.

## Lizenz & Autor

Entwickelt von **bitarbyter** (*Erzbyte* – kompakte Open-Source-Werkzeuge aus dem Erzgebirge).  
Veröffentlicht unter der [MIT-Lizenz](https://github.com).
