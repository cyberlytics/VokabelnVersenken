

**1. Vitest installieren** (falls noch nicht vorhanden)
```bash
npm install --save-dev vitest
```

**2. In `package.json` die Scripts ergänzen**
```json
"scripts": {
  "test": "vitest run",
  "test:watch": "vitest"
}
```

**3. Tests ausführen**
```bash
npm test              # einmalig durchlaufen
npm run test:watch    # watch mode (re-runs bei Änderungen)
```

---

**Wichtig:** Dein Projekt braucht `"type": "module"` in der `package.json` – Vite-Projekte haben das normalerweise bereits. Falls die Tests mit einem Import-Fehler abstürzen, kurz prüfen ob das drin steht.