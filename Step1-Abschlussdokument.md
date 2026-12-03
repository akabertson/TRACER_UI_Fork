# Step 1: Abschlussdokument (Unterschritte 1.0, 1A, 1B, 1C)

Gesammelt aus den Abgaben der vier Unterschritte: Punkt 3 (Abweichungen und offene Fragen) und Punkt 6 (unsichere Stellen). Code-Repo `akabertson/TRACER_UI_Fork`, Basis `72f419a`.

| Schritt | Branch | Commit | Stand |
|---|---|---|---|
| 1.0 Vertrag | `claude/step1-0-contract` | `510a5c7` | in Unity kompiliert, in master |
| 1A Theme | `claude/step1a-theme` | `4b5623e` | in Unity kompiliert, Prefabs umgebaut, in master |
| 1B Views | `claude/step1b-views` | `ac73482` | in Unity kompiliert, Prefabs umgebaut, in master |
| 1C Builder | `claude/step1c-builder` | `7bc77ec` | **nur gepusht, noch nicht in Unity geprüft** |

---

## Teil A: Abweichungen und offene Fragen (Punkt 3)

### 1.0 Vertrag
- Abweichungen vom Plan: keine. Die drei Dateien sind wörtlich aus Plan-Abschnitt 5.
- **Widerspruch Plan ↔ Regel 10:** Der Plan verlangt die Vertragsdateien „mit `.meta`“, Regel 10 verbietet mir `.meta`-Dateien. Ich habe Regel 10 befolgt, die `.meta`-Dateien hat ein Mensch in Unity erzeugt. **Erledigt** (Commit `a46a1f7`).
- Offen war, ob die Assembly `MenuCreatorModuleAssembly` `UIManager` und `MenuItem` auflöst. **Erledigt:** Unity kompiliert.

### 1A Theme
- Abweichungen vom Plan: keine. Drei Detailentscheidungen im Rahmen des Plans:
  - `ThemedSelectable`: pro Zustand eine Checkbox „apply“ plus Token.
  - `ThemedText`: Font wird immer gesetzt (bleibt unverändert, wenn `defaultFont` leer ist). Farbe und Stil sind optional (Standard: Farbe an, Stil aus).
  - `ThemedComponent`: `OnEnable` läuft im Edit-Mode nicht (kein `[ExecuteAlways]`). Die Vorschau im Editor geht nur über „Apply Theme“, damit beim bloßen Öffnen eines Prefabs nichts geändert wird.
- Hinweis: Der Plan nennt das Theme `DATA_VPET_Colors`. Der Typ heißt `VPETUISettings`, `UIManager` lädt ihn mit `Resources.Load("DATA_VPET_Colors")`. Ich lade genauso.

### 1B Views
1. **`VectorInputView` hält eine Arbeitskopie der Komponenten.** Der alte Code hat den Vektorwert beim Bauen einmal gemerkt und nie aktualisiert. Wäre das hier genauso, würde das Bearbeiten eines Feldes die anderen Komponenten mit alten Werten überschreiben, sobald die View sich selbst aktualisiert. Deshalb wird die Arbeitskopie bei `hasChanged` neu gelesen. Das fällt unter die Ausnahme „Wert-Aktualisierung“ aus Plan-Abschnitt 8. **Bitte vom Architekten bestätigen lassen.**
2. **Texturen aufräumen:** `ImageView` und `RpcButtonView` zerstören ihr zur Laufzeit erzeugtes Sprite und die Textur in `OnDestroy`. Der alte Code hat sie liegen lassen. Optisch nicht sichtbar, steht aber nicht im Plan.
3. **`NumberInputView`-Updates ändern das Verhalten leicht:** Nach jedem Schreiben setzt `hasChanged` den Text auf `Wert.ToString()`. Beim FLOAT-Feld ersetzt das die getippte Schreibweise (z. B. „01“ wird „1“). Das folgt aus der Plan-Vorgabe, dass Views sich selbst aktualisieren.
4. **`MenuVectorField`-Aufbau:** Der Plan lässt den Prefab-Aufbau offen. Ich habe zwei Referenzen vorgesehen: Feld-Prefab (`TMP_InputField` des `MenuNumberInputField`) und optional einen Container.

### 1C Builder und Weiche
1. **Fehlende Referenz `Panel_Menu` im Vertrag.** `MenuCanvasView` hat keine Referenz auf das Titel-Hintergrund-Image `Panel_Menu`. Die Farbzeile für den Titel-Hintergrund steht laut Plan „vorerst“ noch in `createMenu`. Ich habe die Zeile **mit dem bisherigen `Find("Panel_Menu")`** behalten (jetzt mit Null-Prüfung). Der Vertrag bleibt unverändert, wie Regel 2 verlangt. Die Farbe setzt ohnehin schon `ThemedGraphic` aus 1A. **Frage an den Architekten:** Soll die Zeile ganz entfallen, sobald `MenuCanvas` die Themed-Komponenten hat (Plan-Abschnitt 7, letzter Schritt)? Das ist die einzige Stelle, an der der Vertrag ein Find nötig lässt.
2. **Prefab-Prüfung vor dem Instanziieren.** Der Plan-Pseudocode instanziiert zuerst und prüft dann auf `MenuElementView`. Ich prüfe stattdessen das Prefab-Asset **vor** dem Instanziieren. Grund: Ein `Destroy` wirkt erst am Frameende, das zerstörte Objekt würde bis dahin als Kind im Parent stehen und `childCount` und die Reihenfolge der Kinder verfälschen. Ergebnis (Warnung einmal pro Key, Fallback auf Legacy) ist gleich.
3. **Null-Prüfung bei der RPC-Layout-Regel.** Der alte Code hätte bei einem RPC-Kind ohne `HorizontalLayoutGroup` im Parent mit einer `NullReferenceException` abgebrochen. Die Regel im `MenuElementBuilder` überspringt diesen Fall (Regel 7: nicht abstürzen). Das ist die einzige inhaltliche Abweichung von der verschobenen Logik.
4. **Eltern-Layout-Regeln laufen nach dem Bauen des Kindes**, der alte Code prüfte die TEXT-Regel davor. Gleichwertig, weil `childCount > 1` nach dem Einfügen dasselbe ist wie `childCount > 0` davor (siehe Plan-Abschnitt 6).
5. **Kein Lizenz-Dateikopf** in den neuen Dateien (Vertragsdateien haben auch keinen). Falls gewünscht, ist das ein kleiner Folge-Commit.
6. **Das Katalog-Asset** `Resources/MenuCreator/DefaultMenuPrefabCatalog.asset` existiert noch nicht. Es muss von Hand angelegt werden (leer, `forceLegacy` aus). Fehlt es, kommt eine Warnung und alles läuft über den alten Weg.
7. Beim Entwickeln der Prefabs fiel auf: Im Repo heißen die neuen Prefabs anders als im Plan (z. B. `MenuPanel_(hSplit)`, `MenuNumberInputField_(VectorField)`). Das betrifft nur die Kataloggliederung, nicht den Code. Der Katalog referenziert die Prefabs direkt.

---

## Teil B: Unsichere Stellen ohne Compiler (Punkt 6)

Alle Stellen von 1.0, 1A und 1B kompilieren laut Rückmeldung in Unity. **Funktional** ungeprüft sind sie bis zum Play-Mode-Test. 1C ist noch gar nicht in Unity gelaufen.

### 1.0
- Keine über den wörtlich vorgegebenen Code hinaus.

### 1A Theme
- `Theme/ThemedComponent.cs:93-94`: Das Kontextmenü „Apply Theme“ steht in der Basisklasse als `protected`-Methode. Unklar, ob Unity es auf den abgeleiteten Komponenten anzeigt. Falls nicht: Attribut in jede Unterklasse kopieren.
- `Theme/ThemedComponent.cs:99` ff.: `Undo.RecordObject` und `EditorUtility.SetDirty` im Kontextmenü unter `#if UNITY_EDITOR`. Standardnutzung, ungetestet.
- `Theme/ThemedText.cs`: `m_fontStyle` ist vom Typ `FontStyles` (Flags-Enum). Im Inspector als Mehrfachauswahl dargestellt, für „Normal“ und „Bold“ unkritisch.
- `Theme/ThemedSelectable.cs:13-22`: Verschachtelte Struct `StateColor` mit `[Serializable]`. Gängig, ungetestet.

### 1B Views
- `Views/TextBoxView.cs`: Leere Unterklasse von `TextView`. Das serialisierte private Feld `m_text` der Basisklasse sollte im Inspector erscheinen. Falls nicht, wird `TextBoxView` zu einer eigenen Kopie von `TextView`.
- `Views/VectorInputView.cs:65`: `Instantiate(m_fieldPrefab, container)` mit einer Komponenten-Referenz auf ein Prefab-Asset. Sollte das Prefab klonen und die geklonte Komponente zurückgeben.
- `Views/VectorInputView.cs:184-189`: Generisches `Subscribe<T>(Parameter<T>)` mit `hasChanged -= handler` in einem Lambda. Abmelden außerhalb der deklarierenden Klasse ist erlaubt.
- `Views/NumberInputView.cs:33` und `:36`: `item.Parameter as Parameter<int>` bzw. `Parameter<float>` setzt voraus, dass der Typ passt (sonst Warnung, kein Absturz).
- `Views/ImageView.cs:26` und `Views/RpcButtonView.cs:55`: `ImageConversion.LoadImage` und `Sprite.Create` unverändert aus dem alten Code. Das `Destroy` von Sprite und Textur in `OnDestroy` ist neu.
- `Views/DropdownView.cs:38`: `AddOptions` ohne vorheriges `ClearOptions`, wie im alten Code. Das Prefab hat keine voreingestellten Optionen (in `MenuDropdown.prefab` geprüft).

### 1C Builder
- `Builder/MenuPrefabCatalogValidator.cs:13`: `[UnityEditor.MenuItem(...)]` bewusst voll qualifiziert, weil `tracer.MenuItem` den Namen `MenuItem` sonst überdeckt. Nicht kompiliert.
- `Builder/MenuPrefabCatalogValidator.cs:77`: Iteration über `SerializedObject` mit `NextVisible` und Prüfung auf leere Objektreferenzen. Gängige API, ungetestet. Optionale Referenzen (z. B. `VectorInputView.m_fieldContainer`, `RpcButtonView.m_icon`, `NumberInputView.m_dragUpdate` bei FLOAT) werden ebenfalls gemeldet, auch wenn sie bewusst leer sind.
- `Builder/MenuPrefabCatalog.cs:13-17`: Verschachtelte Struct `Entry` mit der `[Serializable]`-Struct `MenuElementPrefabKey` und private `[SerializeField]`-Felder in einer Struct. Gängig, ungetestet. Auch im Inspector sieht man die Felder dann als „M Type“, „M Parameter Type“ und „M Variant“.
- `Builder/MenuElementPrefabKey.cs:48`: `obj is MenuElementPrefabKey other && Equals(other)` (C# 7-Muster, in C# 9 erlaubt).
- `Builder/MenuElementBuilder.cs:54`: `out GameObject prefab` als Inline-Deklaration (C# 7).
- `Builder/MenuElementBuilder.cs:76`: `GameObject.Instantiate(prefab, parentObject.transform)` wie im alten Code (`worldPositionStays` Standard).
- `Builder/MenuElementBuilder.cs:91-109`: Eltern-Layout-Regeln mit `GetChild(0)` (aus dem alten Code übernommen, nicht neu geschrieben). Reihenfolge und Zeitpunkt gegenüber dem alten Code verschoben (siehe 1C, Punkt 4).
- `Builder/LegacyElementBuilder.cs`: Der verschobene Switch ist zeilengleich mit dem alten Code. Ich habe ihn per Skript ausgeschnitten und genau drei Änderungen gemacht: Methode `createMenufromTree` → `Build` (public), Kinder über `m_builder.Build`, beide Layout-Regeln entfernt. Ein `diff` gegen das alte `MenuCreatorModule.cs` zeigt nur diese Unterschiede. Veraltete APIs (`enableWordWrapping`) bleiben absichtlich stehen, erzeugen aber Warnungen.
- `MenuCreatorModule.cs:81`: `Resources.Load<MenuPrefabCatalog>("MenuCreator/DefaultMenuPrefabCatalog")`. Der Pfad muss genau zu `Resources/MenuCreator/DefaultMenuPrefabCatalog.asset` passen.
- `MenuCreatorModule.cs:124 und :152-155`: Der Typ von `menuTitle` ist jetzt `TMP_Text` (statt `TextMeshProUGUI`), damit `MenuCanvasView.Title` ohne Cast passt. `font`, `fontSize`, `color` und `text` stehen auf `TMP_Text`.
- Es gibt keinen Compiler in dieser Umgebung. Ich habe `dotnet`, `mcs` und `csc` nicht gefunden.
