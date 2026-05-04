# User Stories – Multiplayer Schiffe versenken

**Stand:** 27. April 2026  
**Projekt:** Browserbasierte Multiplayer-Webanwendung Vokabeln versenken  
**Stack:** Backend .NET/C#, Web-Frontend  
**Scope:** US-01 bis US-21 = MVP | US-22 bis US-25 = Erweiterungen (nicht MVP)

---

## Kategorie 1: Spielbeitritt

---

### US-01: Spiel erstellen

**Als** Nutzer **möchte ich** eine neue Spielpartie erstellen können, **damit ich** auf einen zweiten Spieler warten und anschließend gegen diesen antreten kann, **weil** ohne eine erstellte Partie kein Multiplayer-Spiel zustande kommen kann.

**Akzeptanzkriterien:**

1.1. Eingabe: Der Nutzer ruft die Startseite der Anwendung auf und klickt die Schaltfläche Neue Partie erstellen. Ausgabe: Das System legt serverseitig eine neue Spielsitzung an und zeigt dem Nutzer einen eindeutigen Raumcode (6-stellige alphanumerische Zeichenkette, z. B. A3F7KQ) sowie den Status Warte auf Mitspieler an.

1.2. Eingabe: Zwei Nutzer befinden sich in derselben Spielsitzung (Spieler 1 hat erstellt, Spieler 2 ist beigetreten). Ausgabe: Das System wechselt automatisch für beide Spieler in die Schiffsplatzierungsphase; der Wartestatus verschwindet ohne manuellen Reload.

1.3. Eingabe: Spieler 1 erstellt eine Partie und schließt danach den Browser-Tab, bevor Spieler 2 beitritt. Ausgabe: Das System beendet die Sitzung nach spätestens 60 Sekunden Inaktivität und gibt den Raumcode frei; ein erneuter Beitrittsversuch über diesen Code liefert die Fehlermeldung Partie nicht gefunden.

1.4. Testdaten: Testfall A – normaler Erstellungsvorgang mit zwei realen Browser-Instanzen (Chrome und Firefox) auf localhost. Testfall B – Inaktivitäts-Timeout mit einem einzelnen Browser-Tab. Testdaten werden manuell durch den Tester erzeugt; kein Datenbankimport erforderlich.

1.5. Click-Pfad (Testfall A): Startseite aufrufen → Neue Partie erstellen klicken → Raumcode notieren → im zweiten Browser denselben Raumcode unter Partie beitreten eingeben → prüfen, ob beide Tabs in die Platzierungsphase wechseln.

---

### US-02: Spiel beitreten

**Als** Nutzer **möchte ich** einer bestehenden Spielpartie über einen Raumcode beitreten können, **damit ich** gegen den Ersteller der Partie antreten kann, **weil** das Spiel ausschließlich im Multiplayer-Modus angeboten wird und daher beide Spieler aktiv verbunden sein müssen.

**Akzeptanzkriterien:**

2.1. Eingabe: Der Nutzer gibt auf der Startseite im Feld Raumcode einen gültigen, noch offenen 6-stelligen Code ein und klickt Beitreten. Ausgabe: Das System verbindet den Nutzer mit der Sitzung und wechselt beide Teilnehmer in die Schiffsplatzierungsphase.

2.2. Eingabe: Der Nutzer gibt einen ungültigen Code ein (weniger als 6 Zeichen, Sonderzeichen oder unbekannte Zeichenkette). Ausgabe: Das System zeigt die Fehlermeldung Ungültiger oder nicht gefundener Raumcode direkt unter dem Eingabefeld an; die Seite wird nicht neu geladen.

2.3. Eingabe: Der Nutzer versucht, einer Partie beizutreten, die bereits zwei Spieler hat. Ausgabe: Das System zeigt die Fehlermeldung Diese Partie ist bereits voll an und verhindert den Beitritt.

2.4. Eingabe: Ein dritter Nutzer versucht, einem laufenden Spiel beizutreten (Partie in der Schussphase). Ausgabe: Das System verweigert den Beitritt mit der Meldung Diese Partie läuft bereits.

2.5. Testdaten: Testfall A – gültiger Code aus US-01-Testfall A. Testfall B – Code XYZ12 (5 Zeichen). Testfall C – Code 000000 (syntaktisch gültig, aber nicht im System). Testfall D – Code einer Partie mit zwei bereits verbundenen Spielern. Alle Codes werden manuell für jeden Testlauf frisch erzeugt.

---

### US-03: Sprachauswahl

**Als** Nutzer **möchte ich** die Sprache der Benutzeroberfläche zwischen Deutsch und Englisch umschalten können, **damit ich** das Spiel vollständig in meiner bevorzugten Sprache verstehen und bedienen kann, **weil** eine unverständliche Oberfläche die Spielbarkeit für nicht deutschsprachige Nutzer verhindert.

**Akzeptanzkriterien:**

3.1. Eingabe: Der Nutzer klickt auf der Startseite die Schaltfläche EN (Englisch). Ausgabe: Sämtliche sichtbaren UI-Texte (Schaltflächen, Statusmeldungen, Fehlertexte, Überschriften) wechseln vollständig ins Englische; kein deutschsprachiges Element bleibt sichtbar.

3.2. Eingabe: Der Nutzer wechselt während einer laufenden Partie von Deutsch auf Englisch. Ausgabe: Die Sprachumschaltung wirkt sofort ohne Seitenneuladung; Spielstand und Spielfeldstatus bleiben unverändert erhalten.

3.3. Eingabe: Der Nutzer öffnet die Anwendung ohne vorherige Spracheinstellung. Ausgabe: Die Standardsprache ist Deutsch; alle Texte erscheinen auf Deutsch.

3.4. Testdaten: Vollständige Liste aller UI-Texte (Schaltflächen, Meldungen, Labels) in einer Referenztabelle mit deutscher und englischer Entsprechung; die Tabelle wird vom Team gepflegt und dient als Soll-Wert beim Test. Testumfang: alle Texte der Referenztabelle werden in beiden Sprachen manuell gegengeprüft.

3.5. Click-Pfad: Startseite aufrufen → Sprache auf EN stellen → jeden UI-Text gegen die Referenztabelle prüfen → Sprache auf DE zurückstellen → erneut prüfen.

---

## Kategorie 2: Schiffsplatzierung

---

### US-04: Schiffe manuell platzieren

**Als** Nutzer **möchte ich** meine Schiffe zu Beginn einer Partie durch Klick und Drag auf dem eigenen Spielfeld positionieren können, **damit ich** eine selbst gewählte Aufstellung verfolgen kann, **weil** die freie Platzierung ein zentrales strategisches Element des Spiels ist.

**Akzeptanzkriterien:**

4.1. Eingabe: Der Nutzer zieht ein Schiff per Drag-and-Drop auf ein freies, regelkonformes Spielfeld-Zielfeld und lässt los. Ausgabe: Das Schiff wird an der gewählten Position grafisch auf dem Spielfeld dargestellt; die belegten Zellen sind farblich markiert.

4.2. Eingabe: Der Nutzer versucht, ein Schiff auf ein bereits belegtes Feld oder außerhalb der Spielfeldgrenzen zu platzieren. Ausgabe: Das Schiff springt zurück in die Ausgangsposition; eine Fehlermeldung Ungültige Platzierung wird angezeigt; das Spielfeld verändert sich nicht.

4.3. Eingabe: Der Nutzer platziert alle vorgeschriebenen Schiffe regelkonform und klickt Platzierung bestätigen. Ausgabe: Das System sendet die Platzierung ans Backend zur Validierung; bei erfolgreicher Validierung wechselt die Anzeige in den Wartestatus bis der Gegner ebenfalls bestätigt hat.

4.4. Eingabe: Der Nutzer möchte ein bereits platziertes Schiff neu positionieren, bevor er die Platzierung bestätigt. Ausgabe: Das Schiff kann erneut aufgenommen und an einer anderen Position abgelegt werden; die alte Position wird freigegeben.

4.5. Testdaten: Spielfeld 10x10 Felder. Schiffsliste gemäß Spielkonfiguration (vgl. US-07). Testfall A – alle Schiffe korrekt platziert. Testfall B – Schiff auf belegtem Feld. Testfall C – Schiff außerhalb der Feldgrenzen. Tester führt alle drei Testfälle manuell in einer Browser-Instanz durch.

---

### US-05: Platzierungsvorschläge erhalten

**Als** Nutzer **möchte ich** aus drei automatisch generierten Vorschlägen für die Schiffsplatzierung auswählen können, **damit ich** schnell in das Spiel einsteigen kann ohne die Platzierung manuell vorzunehmen, **weil** nicht alle Spieler die strategische Positionierung als primären Spielspaß empfinden.

**Akzeptanzkriterien:**

5.1. Eingabe: Der Nutzer klickt in der Platzierungsphase auf die Schaltfläche Vorschläge anzeigen. Ausgabe: Das System zeigt genau drei unterschiedliche, regelkonforme Schiffsplatzierungen als Vorschau an (z. B. als drei nummerierte Miniatur-Spielfelder).

5.2. Eingabe: Der Nutzer wählt einen der drei Vorschläge per Klick aus. Ausgabe: Die Schiffe des gewählten Vorschlags werden auf dem Spielfeld übernommen und grafisch dargestellt; der Nutzer kann die Platzierung anschließend noch manuell anpassen oder direkt bestätigen.

5.3. Eingabe: Das System generiert die drei Vorschläge. Ausgabe: Alle drei Vorschläge sind untereinander verschieden (keine identischen Aufstellungen); jeder Vorschlag erfüllt alle Platzierungsregeln (keine Überlappungen, alle Schiffe innerhalb der Grenzen, korrekte Anzahl).

5.4. Testdaten: Automatisch durch das System generiert. Prüfung durch 10 aufeinanderfolgende Klicks auf Vorschläge anzeigen; in keinem der 10 Durchläufe dürfen zwei der drei angezeigten Vorschläge identisch sein. Regelkonformität jedes Vorschlags wird per Backend-Validator-Unit-Test geprüft.

---

### US-06: Platzierung auf Regelkonformität prüfen lassen

**Als** Nutzer **möchte ich** unmittelbar nach dem Platzieren eines Schiffes eine Rückmeldung erhalten, ob die Platzierung regelkonform ist, **damit ich** Fehler sofort korrigieren kann ohne auf eine Serverantwort warten zu müssen, **weil** eine verzögerte Fehlermeldung den Spielaufbau unnötig verlangsamt.

**Akzeptanzkriterien:**

6.1. Eingabe: Der Nutzer platziert ein Schiff so, dass es ein bereits belegtes Feld überlappt. Ausgabe: Das Frontend markiert die betroffenen Felder rot und zeigt den Text Schiffe dürfen sich nicht überlappen innerhalb von 200 ms an, ohne eine Server-Anfrage zu senden.

6.2. Eingabe: Der Nutzer platziert ein Schiff teilweise außerhalb der Spielfeldgrenzen. Ausgabe: Das Frontend verhindert das Ablegen und zeigt den Text Schiff liegt außerhalb des Spielfelds an.

6.3. Eingabe: Der Nutzer bestätigt eine korrekte Gesamtplatzierung. Ausgabe: Das Backend validiert die Platzierung erneut serverseitig und gibt bei Erfolg HTTP 200 zurück; bei Abweichung (manipulierte Anfrage) gibt das Backend HTTP 400 mit einer Fehlerbeschreibung zurück und die Platzierung wird abgelehnt.

6.4. Testdaten: Testfall A – Überlappung: Schiff A auf Felder A1–A3, Schiff B auf Felder A2–A4. Testfall B – Grenzüberschreitung: Schiff der Länge 4 ab Feld J8 horizontal. Testfall C – manipulierte HTTP-Anfrage mit ungültigen Koordinaten, gesendet via Postman an den Platzierungs-Endpunkt. Alle Koordinaten folgen dem Schema Buchstabe (A–J) + Zahl (1–10).

---

### US-07: Vorgeschriebene Schiffsanzahl einhalten

**Als** Nutzer **möchte ich** jederzeit sehen, wie viele und welche Schiffe ich noch platzieren muss, **damit ich** die Platzierungsphase vollständig abschließen kann, **weil** das Spiel erst beginnen darf wenn beide Spieler alle vorgeschriebenen Schiffe regelkonform positioniert haben.

**Akzeptanzkriterien:**

7.1. Eingabe: Die Platzierungsphase beginnt. Ausgabe: Das System zeigt eine nummerierte Liste der zu platzierenden Schiffe mit Name, Größe und aktuellem Status (noch zu platzieren / platziert) an. Die Liste enthält: 1 Schiff der Größe 5 (Destroyer), 1 Schiff der Größe 4, 2 Schiffe der Größe 3, 1 Schiff der Größe 2.

7.2. Eingabe: Der Nutzer platziert ein Schiff erfolgreich. Ausgabe: Das entsprechende Schiff in der Liste wechselt den Status von noch zu platzieren auf platziert; die Schaltfläche Platzierung bestätigen bleibt deaktiviert solange noch Schiffe den Status noch zu platzieren haben.

7.3. Eingabe: Alle Schiffe sind platziert. Ausgabe: Die Schaltfläche Platzierung bestätigen wird aktiv; alle Listeneinträge zeigen den Status platziert.

7.4. Testdaten: Schiffsliste gemäß 7.1. Testfall A – schrittweises Platzieren aller 6 Schiffe; nach jedem Schritt wird der Listenstatus geprüft. Testfall B – Versuch, Platzierung bestätigen zu klicken während noch ein Schiff fehlt (Button muss inaktiv sein).

---

### US-08: Eigene Schiffe grafisch auf dem Spielfeld sehen

**Als** Nutzer **möchte ich** meine platzierten Schiffe als grafische Darstellung auf meinem Spielfeld sehen, **damit ich** den aktuellen Stand meiner Aufstellung auf einen Blick erfassen kann, **weil** eine rein textuelle Darstellung die räumliche Orientierung auf dem Spielfeld wesentlich erschwert.

**Akzeptanzkriterien:**

8.1. Eingabe: Der Nutzer platziert ein Schiff auf dem Spielfeld. Ausgabe: Das Schiff wird als zusammenhängendes grafisches Element (z. B. farbige Zellen oder Icon) auf den belegten Feldern dargestellt; die Darstellung unterscheidet sich visuell je nach Schiffstyp.

8.2. Eingabe: Der Gegner trifft eines der Schiffe des Nutzers. Ausgabe: Das getroffene Feld des Schiffs wird mit einem Treffer-Symbol (z. B. rotem X) markiert; nicht getroffene Felder desselben Schiffs bleiben unverändert.

8.3. Eingabe: Ein Schiff des Nutzers wird vollständig versenkt. Ausgabe: Alle Felder des versenkten Schiffs werden mit einem Versenkt-Symbol markiert; der Schiffstyp bleibt erkennbar.

8.4. Testdaten: Testfall A – Platzierung eines Schiffs der Größe 5 auf A1–A5; visuelle Prüfung der Darstellung. Testfall B – Simulierter Treffer auf A3; Prüfung der Treffer-Markierung. Testfall C – Alle Felder A1–A5 werden als getroffen markiert; Prüfung der Versenkt-Darstellung. Soll-Darstellung wird vorab im UI-Design festgelegt und dient als visuelle Referenz.

---

## Kategorie 3: Spielverlauf

---

### US-09: Abwechselnd schießen

**Als** Nutzer **möchte ich** abwechselnd mit dem Gegner einen Schuss auf das gegnerische Spielfeld abgeben können, **damit ich** das Spiel nach den klassischen Regeln von Schiffe versenken durchführen kann, **weil** das Zugsystem die Grundlage der fairen Spielmechanik ist.

**Akzeptanzkriterien:**

9.1. Eingabe: Es ist der Zug des Nutzers. Ausgabe: Das gegnerische Spielfeld ist für einen Klick freigegeben; ein Hinweistext zeigt Du bist am Zug an; das eigene Spielfeld ist nicht klickbar.

9.2. Eingabe: Der Nutzer klickt auf ein noch nicht beschossenes Feld des Gegners. Ausgabe: Das System registriert den Schuss, gibt das Ergebnis zurück und übergibt den Zug an den Gegner; der Hinweistext wechselt zu Gegner ist am Zug.

9.3. Eingabe: Der Nutzer versucht, während des gegnerischen Zuges auf ein Feld zu klicken. Ausgabe: Das System ignoriert den Klick; das Spielfeld des Gegners ist nicht klickbar; keine Fehlermeldung ist notwendig, aber optionales visuelles Feedback (z. B. gesperrter Cursor) ist erlaubt.

9.4. Eingabe: Der Nutzer versucht, ein bereits beschossenes Feld erneut zu beschießen. Ausgabe: Das System ignoriert den Klick; das Feld bleibt mit seinem bisherigen Status markiert.

9.5. Testdaten: Zwei Browser-Instanzen (Spieler 1 und Spieler 2) auf localhost. Testfall A – normaler Zugwechsel über 10 Züge; nach jedem Schuss wird geprüft, bei welchem Spieler das Spielfeld klickbar ist. Testfall B – Klick auf gesperrtes Spielfeld während des Gegnerzuges.

---

### US-10: Schussergebnis angezeigt bekommen

**Als** Nutzer **möchte ich** nach jedem abgegebenen Schuss unmittelbar das Ergebnis (Wasser, Treffer oder Versenkt) angezeigt bekommen, **damit ich** meinen Spielfortschritt nachvollziehen und meine nächste Aktion strategisch planen kann, **weil** das unmittelbare Feedback ein wesentliches Element des Spielerlebnisses ist.

**Akzeptanzkriterien:**

10.1. Eingabe: Der Nutzer schießt auf ein Feld ohne Schiff. Ausgabe: Das Feld wird mit dem Symbol für Wasser (z. B. blaues W oder Kreis) markiert; eine Statusmeldung zeigt Wasser! an; der Statuscode des Feldes ist 1.

10.2. Eingabe: Der Nutzer schießt auf ein Feld mit einem Schiff ohne es zu versenken. Ausgabe: Das Feld wird mit dem Symbol für Treffer (z. B. rotes X) markiert; eine Statusmeldung zeigt Treffer! an; der Statuscode des Feldes ist 2.

10.3. Eingabe: Der Nutzer schießt auf das letzte verbleibende Feld eines gegnerischen Schiffs. Ausgabe: Alle Felder des Schiffs werden als versenkt markiert; eine Statusmeldung zeigt Versenkt – [Schiffsname]! an; der Statuscode liegt zwischen 3 und 7 entsprechend dem Schiffstyp.

10.4. Eingabe: Das System liefert ein Schussergebnis zurück. Ausgabe: Die Darstellung des Ergebnisses auf dem Spielfeld erscheint innerhalb von 500 ms nach dem Klick des Nutzers.

10.5. Testdaten: Vordefinierte Schiffsaufstellung des Gegners (fest codiert für Testzwecke): Destroyer auf B1–B5, weiteres Schiff auf D3–D6. Testfall A – Schuss auf A1 (Wasser). Testfall B – Schuss auf B2 (Treffer). Testfall C – Schüsse auf B1, B3, B4, B5 (bereits eingetragen als getroffen), dann B2 (Versenkt).

---

### US-11: Versenkten Schiffstyp angezeigt bekommen

**Als** Nutzer **möchte ich** nach dem Versenken eines gegnerischen Schiffs den Namen und die Größe des versenkten Schiffs angezeigt bekommen, **damit ich** weiß welche Schiffe des Gegners noch übrig sind, **weil** diese Information für die strategische Planung der weiteren Züge entscheidend ist.

**Akzeptanzkriterien:**

11.1. Eingabe: Der Nutzer versenkt ein Schiff des Gegners. Ausgabe: Eine Meldung erscheint mit dem Text Versenkt: [Schiffsname] (Größe [n]); die Meldung ist für mindestens 3 Sekunden sichtbar.

11.2. Eingabe: Ein Schiff wird versenkt. Ausgabe: Das versenkende Spielfeld markiert alle Felder des Schiffs vollständig als versenkt und zeigt den Schiffstyp grafisch erkennbar an (unterscheidbar von lediglich getroffenen Feldern).

11.3. Eingabe: Der Nutzer hat mehrere Schiffe des Gegners versenkt. Ausgabe: Eine Übersichtsanzeige (z. B. seitliche Liste) zeigt dauerhaft alle bisher versenkten Schiffstypen mit Name und Größe an.

11.4. Testdaten: Vordefinierte Testaufstellung mit allen Schiffstypen (gemäß US-07). Jedes Schiff wird in einem separaten Testfall vollständig versenkt; für jeden Testfall wird geprüft ob Name, Größe und Statuscode korrekt angezeigt werden. Statuscodes: Destroyer (Größe 5) = 7, weitere Zuordnungen laut Systemspezifikation.

---

### US-12: Gegnerisches Spielfeld mit Schusshistorie einsehen

**Als** Nutzer **möchte ich** das gegnerische Spielfeld mit allen meinen bisherigen Schüssen und deren Ergebnissen sehen, **damit ich** bereits beschossene Felder nicht erneut auswähle, **weil** eine fehlende Übersicht zu unnötigen Fehlzügen führt und das Spielerlebnis beeinträchtigt.

**Akzeptanzkriterien:**

12.1. Eingabe: Der Nutzer hat in der aktuellen Partie 10 Schüsse abgegeben. Ausgabe: Alle 10 beschossenen Felder sind auf dem gegnerischen Spielfeld mit dem korrekten Ergebnis-Symbol (Wasser, Treffer, Versenkt) markiert; unbeschossene Felder sind neutral dargestellt.

12.2. Eingabe: Der Nutzer ist nicht am Zug und betrachtet das gegnerische Spielfeld. Ausgabe: Das Spielfeld zeigt denselben Stand wie zu Beginn des gegnerischen Zuges; Felder, die der Gegner in seinem Zug getroffen hat, werden auf dem eigenen Spielfeld (nicht dem gegnerischen) aktualisiert.

12.3. Eingabe: Die Partie wird fortgesetzt. Ausgabe: Zu keinem Zeitpunkt werden die Positionen gegnerischer Schiffe angezeigt, die nicht getroffen wurden; nur Treffer, Wasser und Versenkt-Markierungen sind sichtbar.

12.4. Testdaten: Skriptgesteuerte Simulation von 20 Zügen auf beiden Seiten mit bekannter Schiffsaufstellung; nach jedem Zug wird der angezeigte Spielfeldstatus mit dem erwarteten Soll-Zustand verglichen. Soll-Zustand wird vor dem Test tabellarisch dokumentiert.

---

### US-13: Eigenes Spielfeld mit gegnerischen Treffern verfolgen

**Als** Nutzer **möchte ich** jederzeit meinen aktuellen Spielfeldstatus inklusive aller Treffer des Gegners auf meinen Schiffen sehen, **damit ich** den Zustand meiner Flotte beurteilen kann, **weil** das Verfolgen der eigenen Verluste für die strategische Einschätzung der Spielsituation notwendig ist.

**Akzeptanzkriterien:**

13.1. Eingabe: Der Gegner trifft ein Feld des Nutzers. Ausgabe: Das getroffene Feld auf dem eigenen Spielfeld wird innerhalb von 500 ms nach dem Schuss des Gegners mit dem Treffer-Symbol aktualisiert, ohne dass der Nutzer die Seite neu laden muss.

13.2. Eingabe: Der Gegner versenkt eines der Schiffe des Nutzers vollständig. Ausgabe: Alle Felder des versenkten Schiffs werden auf dem eigenen Spielfeld mit dem Versenkt-Symbol markiert; eine Statusmeldung zeigt Dein [Schiffsname] wurde versenkt an.

13.3. Eingabe: Der Nutzer betrachtet sein eigenes Spielfeld. Ausgabe: Nicht getroffene Schiffsfelder sind für den Nutzer selbst weiterhin sichtbar (da er seine eigene Aufstellung kennt); Wasser-Felder des Gegners sind als Wasser-Treffer auf dem eigenen Feld markiert.

13.4. Testdaten: Zwei Browser-Instanzen; Spieler 2 schießt gezielt auf bekannte Schiffspositionen von Spieler 1 (Aufstellung aus US-08 Testfall A). Nach jedem Schuss wird auf dem Tab von Spieler 1 geprüft, ob die Markierung korrekt und zeitnah erscheint.

---

### US-14: Feldstatus visuell unterscheiden

**Als** Nutzer **möchte ich** den Status jedes Feldes (unbekannt, Wasser, Treffer, versenkt) auf beiden Spielfeldern eindeutig anhand unterschiedlicher visueller Darstellungen erkennen können, **damit ich** die Spielsituation ohne verbale Erklärung auf einen Blick erfassen kann, **weil** eine einheitliche oder unklare Farbgebung die Spielbarkeit erheblich einschränkt.

**Akzeptanzkriterien:**

14.1. Eingabe: Das Spielfeld wird dargestellt. Ausgabe: Die vier Feldzustände (unbekannt, Wasser, Treffer, versenkt) werden durch vier visuell eindeutig unterscheidbare Darstellungen (unterschiedliche Farben oder Symbole) angezeigt; die Darstellung ist in einer UI-Referenz dokumentiert.

14.2. Eingabe: Eine farbenblinde Person (Rot-Grün-Sehschwäche) betrachtet das Spielfeld. Ausgabe: Die vier Zustände sind auch ohne Rot-Grün-Unterscheidung erkennbar (z. B. durch zusätzliche Symbole oder Muster).

14.3. Eingabe: Der Nutzer möchte einen Feldstatus nachschlagen. Ausgabe: Eine Legende auf der Spielseite erklärt alle vier Feldzustände mit Symbol und Bezeichnung.

14.4. Testdaten: Visueller Test mit einem Tester ohne Farbsehschwäche und einem Simulator für Rot-Grün-Sehschwäche (z. B. Browser-Plugin). Alle vier Zustände werden auf einem Testspielfeld manuell gesetzt und gegen die UI-Referenz geprüft.

---

## Kategorie 4: Spielende

---

### US-15: Spielergebnis angezeigt bekommen

**Als** Nutzer **möchte ich** am Ende einer Partie eindeutig angezeigt bekommen, ob ich gewonnen oder verloren habe, **damit ich** das Spielergebnis ohne Interpretation selbst ablesen kann, **weil** ein unklares oder ausbleibendes Spielende-Signal das Spielerlebnis unvollständig wirken lässt.

**Akzeptanzkriterien:**

15.1. Eingabe: Der Nutzer versenkt das letzte Schiff des Gegners. Ausgabe: Das System zeigt innerhalb von 500 ms ein Spielende-Overlay mit der Aufschrift Du hast gewonnen an; das Spielfeld ist nicht mehr klickbar.

15.2. Eingabe: Der Gegner versenkt das letzte Schiff des Nutzers. Ausgabe: Das System zeigt innerhalb von 500 ms ein Spielende-Overlay mit der Aufschrift Du hast verloren an; das Spielfeld ist nicht mehr klickbar.

15.3. Eingabe: Das Spielende-Overlay erscheint. Ausgabe: Das Overlay zeigt zusätzlich die Gesamtanzahl der Züge beider Spieler sowie die Dauer der Partie in Minuten und Sekunden an.

15.4. Testdaten: Zwei Browser-Instanzen mit vordefinierten Aufstellungen (alle Schiffe auf bekannten Feldern). Spieler 1 versenkt nacheinander alle Schiffe von Spieler 2 in vorher dokumentierter Reihenfolge. Anschließend wird der Test mit vertauschten Rollen wiederholt (Spieler 2 gewinnt).

---

### US-16: Neue Partie starten

**Als** Nutzer **möchte ich** nach Spielende direkt eine neue Partie starten können, **damit ich** ohne Umwege über die Startseite erneut spielen kann, **weil** ein fehlender Neustart-Weg den Spielfluss für Nutzer mit Wiederholungsabsicht unterbricht.

**Akzeptanzkriterien:**

16.1. Eingabe: Das Spielende-Overlay wird angezeigt. Ausgabe: Das Overlay enthält zwei Schaltflächen: Neue Partie erstellen und Zurück zur Startseite.

16.2. Eingabe: Der Nutzer klickt Neue Partie erstellen. Ausgabe: Das System erstellt eine neue Spielsitzung (analog US-01) und zeigt dem Nutzer einen neuen Raumcode an; der vorherige Spielstand wird vollständig verworfen.

16.3. Eingabe: Beide Spieler klicken nach Spielende auf Neue Partie erstellen (unabhängig voneinander). Ausgabe: Jeder Spieler erhält eine eigene neue Sitzung; die Sitzungen werden nicht automatisch miteinander verknüpft.

16.4. Testdaten: Testfall A – Spielende herbeiführen (vgl. US-15), dann Neue Partie erstellen klicken; prüfen ob ein neuer Raumcode generiert wird und das Spielfeld geleert ist. Testfall B – Zurück zur Startseite klicken; prüfen ob die Startseite angezeigt wird.

---

## Kategorie 5: Grafik und Benutzeroberfläche

---

### US-17: Schiffstypen grafisch unterscheiden

**Als** Nutzer **möchte ich** die verschiedenen Schiffstypen auf dem Spielfeld grafisch voneinander unterscheiden können, **damit ich** auf einen Blick erkennen kann welche Schiffe des Gegners bereits versenkt wurden, **weil** identisch dargestellte Schiffe die Auswertung des Spielfeldes unnötig erschweren.

**Akzeptanzkriterien:**

17.1. Eingabe: Mehrere Schiffstypen sind auf dem Spielfeld platziert oder versenkt. Ausgabe: Jeder Schiffstyp wird durch eine eindeutige grafische Darstellung (unterschiedliche Farbe, Form oder Bezeichnung) repräsentiert; die Darstellungen sind in der UI-Referenz dokumentiert.

17.2. Eingabe: Ein Schiff wird versenkt. Ausgabe: Die grafische Darstellung des versenkten Schiffs bleibt dem Schiffstyp zuordenbar (kein einheitliches Versenkt-Symbol, das den Typ verdeckt).

17.3. Eingabe: Der Nutzer betrachtet die Schiffsübersicht (vgl. US-11 AK 11.3). Ausgabe: Jeder Schiffstyp ist namentlich und grafisch aufgeführt mit Angabe von Name und Länge; die Reihenfolge ist nach Länge absteigend sortiert.

17.4. Testdaten: Alle 6 Schiffstypen (gemäß US-07) werden nacheinander auf einem Testspielfeld platziert und visuell gegen die UI-Referenz geprüft. Anschließend werden alle Schiffe versenkt und die Darstellung erneut geprüft.

---

### US-18: Versenkte Schiffe auf dem Spielfeld markiert sehen

**Als** Nutzer **möchte ich** versenkte Schiffe auf beiden Spielfeldern deutlich als versenkt markiert sehen, **damit ich** den Spielverlauf und den verbleibenden Flottenstand beider Seiten nachvollziehen kann, **weil** eine fehlende oder unklare Versenkt-Markierung den Überblick über den Spielstand erschwert.

**Akzeptanzkriterien:**

18.1. Eingabe: Ein Schiff wird versenkt. Ausgabe: Alle Felder des Schiffs werden mit einem Versenkt-Symbol markiert, das sich visuell von der Treffer-Markierung (Statuscode 2) unterscheidet.

18.2. Eingabe: Der Nutzer betrachtet das gegnerische Spielfeld nach mehreren Versenkungen. Ausgabe: Alle versenkten Schiffe sind vollständig markiert; nicht versenkte, nur getroffene Felder zeigen weiterhin die Treffer-Markierung.

18.3. Eingabe: Das eigene Schiff wird versenkt. Ausgabe: Das Spielfeld des Nutzers markiert alle Felder des eigenen versenkten Schiffs entsprechend; die Darstellung ist konsistent mit der Darstellung versenkter gegnerischer Schiffe.

18.4. Testdaten: Zwei Browser-Instanzen; Spieler 2 versenkt nacheinander zwei Schiffe von Spieler 1. Nach jeder Versenkung wird auf beiden Tabs geprüft ob die Markierungen korrekt gesetzt sind und die Treffer-Markierung der verbleibenden getroffenen Felder erhalten bleibt.

---

### US-19: Intuitive deutschsprachige Benutzeroberfläche bedienen

**Als** Nutzer **möchte ich** eine klar strukturierte Benutzeroberfläche mit deutschen Beschriftungen vorfinden, **damit ich** alle Funktionen ohne Anleitung sofort finden und nutzen kann, **weil** eine unübersichtliche oder fremdsprachige Oberfläche die Zugänglichkeit des Spiels für deutschsprachige Nutzer einschränkt.

**Akzeptanzkriterien:**

19.1. Eingabe: Die Anwendung wird erstmalig ohne Spracheinstellung geöffnet. Ausgabe: Alle sichtbaren Texte (Schaltflächen, Labels, Statusmeldungen, Fehlertexte) sind auf Deutsch; kein englischsprachiger Text ist sichtbar (Ausnahme: Eigennamen, Fachbegriffe ohne deutsches Äquivalent).

19.2. Eingabe: Ein neuer, ungeschulter Nutzer soll eine Partie bis zum Spielende durchspielen. Ausgabe: Der Nutzer schafft dies ohne externe Hilfe innerhalb von 5 Minuten; gemessen in einem Usability-Test mit 3 Testpersonen.

19.3. Eingabe: Der Nutzer befindet sich in einer beliebigen Phase des Spiels. Ausgabe: Es ist immer ersichtlich in welcher Phase sich das Spiel befindet (Platzierung, Mein Zug, Gegner ist am Zug, Spielende); die aktuelle Phase ist durch einen Statustext oder eine Hervorhebung kenntlich gemacht.

19.4. Testdaten: Usability-Test mit 3 Testpersonen ohne Vorkenntnisse; Aufgabe: Eine Partie von Beginn bis Spielende durchführen. Gemessen werden: Benötigte Zeit, Anzahl der Fehlerklicks und subjektives Verständnis per 5-Punkte-Skala. Ziel: Alle Testpersonen erreichen das Spielende in unter 5 Minuten.

---

## Kategorie 6: Validierung und Sicherheit

---

### US-20: Spielregeln serverseitig durchsetzen lassen

**Als** Nutzer **möchte ich** sicher sein, dass alle Spielregeln vom Server geprüft und durchgesetzt werden, **damit ich** nicht durch einen Mitspieler benachteiligt werde, der die Client-Logik manipuliert, **weil** clientseitige Validierung allein keinen zuverlässigen Schutz gegen Manipulation bietet.

**Akzeptanzkriterien:**

20.1. Eingabe: Ein Spieler sendet eine manipulierte HTTP-Anfrage mit einer ungültigen Schiffsplatzierung direkt an den Platzierungs-Endpunkt (z. B. überlappende Schiffe, falsche Koordinaten). Ausgabe: Das Backend antwortet mit HTTP 400 und einer Fehlerbeschreibung; die Platzierung wird nicht gespeichert.

20.2. Eingabe: Ein Spieler sendet eine manipulierte HTTP-Anfrage für einen Schuss auf ein bereits beschossenes Feld oder während des gegnerischen Zuges. Ausgabe: Das Backend antwortet mit HTTP 400 und einer Fehlerbeschreibung; der Spielstand ändert sich nicht.

20.3. Eingabe: Ein Spieler sendet eine HTTP-Anfrage mit Koordinaten außerhalb des gültigen Bereichs (z. B. Zeile K oder Spalte 11). Ausgabe: Das Backend antwortet mit HTTP 400; der Spielstand ändert sich nicht.

20.4. Testdaten: Alle manipulierten Anfragen werden mit Postman an die Endpunkte /api/place und /api/shoot gesendet. Testfall A – überlappende Platzierung (Koordinaten A1–A3 und A2–A4). Testfall B – Doppelschuss auf B5. Testfall C – Schuss auf Koordinate K11. Für jeden Testfall wird HTTP-Statuscode und Response-Body dokumentiert.

---

### US-21: Platzierungsfehler sofort im Frontend gemeldet bekommen

**Als** Nutzer **möchte ich** bei einer ungültigen Schiffsplatzierung eine sofortige Rückmeldung direkt im Browser erhalten, **damit ich** den Fehler ohne Wartezeit auf eine Serverantwort korrigieren kann, **weil** eine rein serverseitige Fehlermeldung die Reaktionszeit und damit die Benutzerfreundlichkeit unnötig verschlechtert.

**Akzeptanzkriterien:**

21.1. Eingabe: Der Nutzer versucht, ein Schiff auf ein bereits belegtes Feld zu ziehen. Ausgabe: Das Frontend zeigt die Fehlermeldung Überlappung nicht erlaubt innerhalb von 200 ms an ohne eine Netzwerkanfrage zu senden; messbar über die Browser-Entwicklertools (kein ausgehender Request im Netzwerk-Tab).

21.2. Eingabe: Der Nutzer versucht, ein Schiff außerhalb der Spielfeldgrenzen zu platzieren. Ausgabe: Das Frontend verhindert das Ablegen und zeigt die Fehlermeldung Außerhalb des Spielfelds innerhalb von 200 ms an; keine Netzwerkanfrage wird gesendet.

21.3. Eingabe: Der Nutzer korrigiert eine fehlerhafte Platzierung und platziert das Schiff regelkonform. Ausgabe: Die Fehlermeldung verschwindet sofort; das Schiff wird an der korrekten Position dargestellt.

21.4. Testdaten: Testfall A – Schiff A auf A1–A3 platzieren, dann Schiff B auf A2–A4 ziehen (Überlappung). Testfall B – Schiff der Größe 4 ab Feld J8 horizontal ziehen (Grenzüberschreitung). Browser-Entwicklertools sind während des Tests geöffnet; im Netzwerk-Tab darf bei den Fehlerfällen kein ausgehender Request erscheinen.

---

## Kategorie 7: Erweiterungen (nicht MVP)

---

### US-22: Einer bestimmten Partie gezielt beitreten

**Als** Nutzer **möchte ich** einer bestimmten Spielpartie über einen vom Ersteller mitgeteilten Raumcode beitreten können, **damit ich** gezielt mit einer mir bekannten Person spielen kann, **weil** ein zufälliges Matching für Nutzer, die gegeneinander spielen möchten, keine geeignete Alternative ist.

**Akzeptanzkriterien:**

22.1. Eingabe: Der Nutzer gibt auf der Startseite einen gültigen Raumcode im Eingabefeld ein und klickt Beitreten. Ausgabe: Das System verbindet den Nutzer mit der zugehörigen offenen Partie (analog US-02 AK 2.1).

22.2. Eingabe: Der Nutzer gibt einen Raumcode ein, der keiner offenen Partie zugeordnet ist. Ausgabe: Das System zeigt die Fehlermeldung Partie nicht gefunden oder bereits beendet an.

22.3. Eingabe: Der Nutzer gibt einen Raumcode ein, der einer bereits vollen Partie zugeordnet ist. Ausgabe: Das System zeigt die Fehlermeldung Diese Partie ist bereits voll an (analog US-02 AK 2.3).

22.4. Testdaten: Testfall A – gültiger Code einer offenen Partie. Testfall B – zufällig generierter, nicht existierender Code (z. B. ZZZZZZ). Testfall C – Code einer Partie mit zwei bereits verbundenen Spielern. Alle Codes werden für jeden Testlauf manuell erzeugt.

---

### US-23: Feldgröße und Schiffanzahl anpassen

**Als** Nutzer **möchte ich** vor Spielbeginn die Größe des Spielfelds sowie die Anzahl und Art der Schiffe konfigurieren können, **damit ich** das Spielerlebnis nach meinen Wünschen anpassen kann, **weil** ein starres Spielfeld die Variabilität und den Langzeitspaß des Spiels einschränkt.

**Akzeptanzkriterien:**

23.1. Eingabe: Der Nutzer öffnet die Spieleinstellungen vor dem Erstellen einer Partie und wählt eine Feldgröße von 8x8. Ausgabe: Das Spielfeld wird in beiden Browser-Instanzen mit 8x8 Feldern dargestellt; die Spiellogik passt sich an die neue Feldgröße an.

23.2. Eingabe: Der Nutzer erhöht die Anzahl der Schiffe der Größe 2 von 1 auf 3. Ausgabe: Beide Spieler müssen in der Platzierungsphase 3 Schiffe der Größe 2 platzieren; die Platzierungsübersicht (vgl. US-07) zeigt die aktualisierte Schiffsliste.

23.3. Eingabe: Der Nutzer wählt eine Feldgröße von 5x5 bei einer Schiffskonfiguration, die mehr Felder benötigt als das Spielfeld bietet. Ausgabe: Das System zeigt eine Warnung Schiffskonfiguration passt nicht auf das gewählte Spielfeld und verhindert das Erstellen der Partie.

23.4. Testdaten: Testfall A – Feldgröße 8x8, Standardschiffskonfiguration. Testfall B – Feldgröße 10x10, erhöhte Schiffanzahl (3 Schiffe der Größe 2). Testfall C – Feldgröße 5x5, Standardschiffskonfiguration (Konfliktfall). Für jeden Testfall wird geprüft ob Spielfeld, Platzierungslogik und Sieg-Bedingung korrekt angepasst werden.

---

### US-24: Soundeffekte und Musik erleben

**Als** Nutzer **möchte ich** während des Spiels akustisches Feedback in Form von Soundeffekten und optionaler Hintergrundmusik erhalten, **damit ich** ein lebendigeres Spielerlebnis genießen kann, **weil** visuelle Rückmeldung allein das Spielerlebnis weniger immersiv gestaltet.

**Akzeptanzkriterien:**

24.1. Eingabe: Der Nutzer gibt einen Schuss ab, der Wasser trifft. Ausgabe: Ein Wasser-Soundeffekt wird abgespielt; der Effekt ist innerhalb von 300 ms nach dem Klick hörbar.

24.2. Eingabe: Der Nutzer gibt einen Schuss ab, der ein Schiff trifft. Ausgabe: Ein Treffer-Soundeffekt (akustisch unterscheidbar vom Wasser-Effekt) wird abgespielt.

24.3. Eingabe: Der Nutzer möchte die Soundeffekte deaktivieren. Ausgabe: Ein Schalter in der Benutzeroberfläche ermöglicht das Stummschalten aller Sounds; der Schalterstand wird für die Dauer der Sitzung beibehalten.

24.4. Testdaten: Testfall A – Schuss auf ein Wasserfeld; Prüfung ob der Wasser-Effekt abgespielt wird (manuelle Hörkontrolle). Testfall B – Schuss auf ein Schiff; Prüfung des Treffer-Effekts. Testfall C – Sounds deaktivieren, dann Schuss abgeben; Prüfung ob kein Ton abgespielt wird. Alle Tests auf einem Gerät mit funktionierender Audioausgabe durchführen.

---

### US-25: Gegen einen computergesteuerten Gegner spielen

**Als** Nutzer **möchte ich** optional gegen einen computergesteuerten Gegner spielen können, **damit ich** auch ohne einen zweiten menschlichen Mitspieler eine vollständige Partie genießen kann, **weil** das ausschließliche Angebot des Multiplayer-Modus Nutzer ohne verfügbaren Mitspieler vom Spielen ausschließt.

**Akzeptanzkriterien:**

25.1. Eingabe: Der Nutzer wählt auf der Startseite die Option Gegen Bot spielen. Ausgabe: Das System startet eine Partie gegen einen computergesteuerten Gegner; die Platzierungsphase beginnt ohne Wartezeit auf einen zweiten menschlichen Spieler.

25.2. Eingabe: Der Bot ist am Zug. Ausgabe: Der Bot gibt innerhalb von 2 Sekunden einen Schuss ab; der Schuss trifft ein noch nicht beschossenes Feld; der Zug wird anschließend an den Nutzer zurückgegeben.

25.3. Eingabe: Der Bot spielt eine vollständige Partie. Ausgabe: Der Bot schießt niemals auf ein bereits beschossenes Feld; die Partie wird korrekt beendet wenn alle Schiffe einer Seite versenkt sind.

25.4. Testdaten: 10 vollständige Partien Nutzer gegen Bot mit zufälligen Schiffsaufstellungen des Nutzers; in keiner Partie darf der Bot ein Feld doppelt beschießen. Prüfung durch Protokollierung aller Bot-Schüsse je Partie und anschließende Auswertung auf Duplikate.

---

*Ende des Dokuments – 25 User Stories, DoR-konform nach allen 10 Kriterien*
