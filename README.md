# ErzDb 🗄️⚡

**Leichtgewichtige In-Memory-JSON-Datenbank ohne externe Abhängigkeiten für Vanilla JS und C#.**

ErzDb hilft dir, kompakte JSON-Sammlungen – etwa für Kiosk-Systeme, Vereins-Tools oder App-Einstellungen – direkt im Speicher zu durchsuchen, zu filtern und zu sortieren, ganz ohne Datenbank-Server oder schwere Bibliotheken.

---

## 💡 Vorteile auf einen Blick

* **Ohne Abhängigkeiten:** Reines ES6-JavaScript bzw. C# – sofort nutzbar ohne Paketmanager oder Build-Tools.
* **Flexibles Filtern:** Unterstützt Platzhalter (`*`, `%`), eigene Callback-Filter, natürliche Sortierung sowie `offset` und `limit`.
* **Ressourcenschonend:** Ideal für Einplatinencomputer, ältere Browser oder schlanke Desktop-Anwendungen.
* **Einheitliches Konzept:** Identische Logik für Web-Oberflächen und .NET-Programme.

---

## 🚀 Schnellstart (JavaScript)

### 1. Skript einbinden

```html
<script src="ErzDb.js"></script>
```

### 2. Dateien laden und abfragen

```javascript
await ErzDb.loadAll(["data/teams.json", "data/matches.json"]);

const treffer = ErzDb.query("teams", {
  where: { ort: "Erz*", aktiv: true },
  sort: ["punkte DESC"],
  limit: 5
});
```

---

## 🛠️ JavaScript-Methoden

* **`ErzDb.loadJson(name, path)`** – Lädt eine einzelne JSON-Datei asynchron unter dem angegebenen Namen.
* **`ErzDb.loadAll(paths)`** – Lädt mehrere Dateien parallel; der Dateiname dient als Tabellenname.
* **`ErzDb.set(name, data)`** – Speichert ein bestehendes Array direkt im Speicher.
* **`ErzDb.get(name)`** – Liefert alle Einträge einer Sammlung als Array.
* **`ErzDb.find(name, fn)`** – Gibt das erste passende Objekt zurück.
* **`ErzDb.filter(name, fn)`** – Filtert alle Einträge über eine eigene Prüffunktion.
* **`ErzDb.count(name, where)`** – Zählt alle oder nur die gefilterten Datensätze.
* **`ErzDb.insert(name, item)`** – Fügt einen neuen Eintrag hinzu.
* **`ErzDb.update(name, fn, patch)`** – Aktualisiert passende Objekte per Objekt-Patch oder Funktion.
* **`ErzDb.remove(name, fn)`** – Löscht alle Einträge, auf die die Bedingung zutrifft.
* **`ErzDb.query(name, options)`** – Kombiniert `where` (Platzhalter & Funktionen), `sort` (`ASC`/`DESC`), `offset` und `limit`.

---

## 🖥️ C#-Variante

Für Windows-Tools oder Dienste steht das gleiche Prinzip auch als kompakte C#-Klasse bereit, sodass beide Welten auf identische JSON-Dateien zugreifen können.

---

## 🚧 Aktueller Stand

* **JavaScript (`ErzDb.js`):** Einsatzbereit im Repository verfügbar.
* **C# (`ErzDb.cs`):** Folgt in Kürze zusammen mit weiteren Praxisbeispielen.

---

## 📄 Lizenz & Autor

Entwickelt von **bitarbyter** (*Erzbyte* – schlanke Open-Source-Software aus dem Erzgebirge).  
Veröffentlicht unter der [MIT-Lizenz](https://github.com) – frei für private und kommerzielle Projekte.
