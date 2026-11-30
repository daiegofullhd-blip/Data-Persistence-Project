# Mission 7 — Manage Scene Flow and Data

## Entrega

- **Simulador:** `C:\Users\darkcubit\Documents\unity\Create with code\Jr-Programmer-Project`
- **Breakout:** `C:\Users\darkcubit\Documents\unity\Create with code\Data-Persistence-Project`
- **Unity:** 6000.3.8f1
- **Origen:** paquetes oficiales de Unity Learn, preservando Assets, Packages y ProjectSettings.

## Jr-Programmer-Project

### Cambios

- `Assets/Scripts/Extended/MainManager.cs`: Singleton, `DontDestroyOnLoad`, color de equipo y serialización JSON robusta en `savefile.json`.
- `Assets/Scripts/Extended/MenuUIHandler.cs`: Start, Exit, ColorPicker, Save y Load.
- `Assets/Scripts/Unit.cs`: aplica el color persistido mediante el sistema `SetColor` original y tolera abrir Main directamente.
- `Assets/Scenes/Menu.unity` y `Assets/Scenes/Main.unity`: eventos de botones y referencias conservando UI, NavMesh y recursos oficiales.
- Scene List: `Menu` 0, `Main` 1.

### Pruebas

- Start y Back probados mediante clics reales.
- Save restauró el color guardado después de elegir otro color.
- Exit guardó el color y detuvo Play Mode.
- Una sesión nueva recuperó el color desde `savefile.json`.
- Los tres Transporter Units recibieron el mismo color; no se coloreó el almacén.
- Main inició directamente sin MainManager y sin excepción.
- Un solo MainManager persistió al volver al menú.
- Se comprobaron 2 Resource Piles, 3 Transporters y `ProductionSpeed = 0.5f`.
- Clic izquierdo real mostró panel Transporter e indicador verde.
- Clic derecho real asignó ResourceType1; se observó movimiento, carga visible de 1 recurso y retorno cíclico.
- Consola final sin errores.

### Preparación para misión 8

- **MainManager:** estado global y persistencia del color.
- **MenuUIHandler:** interacción del menú y sincronización visual del ColorPicker.
- **Unit:** base abstracta de unidades, navegación y color común.
- **Singleton:** conserva una instancia entre escenas y destruye duplicados.
- **Entre escenas:** datos en memoria mediante `DontDestroyOnLoad`.
- **Entre sesiones:** datos serializados a JSON en `Application.persistentDataPath`.
- **Abstracción:** `Unit` y las interfaces de contenido esconden detalles comunes.
- **Encapsulación:** campos internos y métodos públicos controlan estado y persistencia.
- **Herencia:** `TransporterUnit` deriva de `Unit` y `ResourcePile` de `Building`.
- **Polimorfismo:** `GoTo`, `BuildingInRange`, `GetName`, `GetData` y `GetContent` se especializan sin reemplazar la arquitectura.

## Data-Persistence-Project

### Cambios

- `Assets/Scenes/Menu.unity`: menú arcade minimalista con TMP InputField, validación, Start, Best Score y Exit.
- `Assets/Scenes/main.unity`: nombre/score actual, mejor récord y botón Menu.
- `Assets/Scripts/DataManager.cs`: Singleton, nombre actual, récord y `highscore.json`.
- `Assets/Scripts/MenuUIController.cs`: valida/recorta nombre, muestra récord y cambia de escena.
- `Assets/Scripts/MainManager.cs`: conserva gameplay original, integra puntos reales, récord, reinicio y regreso al menú.
- Scene List: `Menu` 0, `main` 1.
- Product Name: `SimpleBreakout`, separado del simulador.

### Persistencia

- `JsonUtility.ToJson` / `FromJson`.
- `Path.Combine(Application.persistentDataPath, "highscore.json")`.
- Manejo seguro de archivo ausente, corrupto o inválido.
- Guardado inmediato únicamente cuando `score > BestScore`; un empate no reemplaza al poseedor.

### Pruebas

- Entrada real de `Diego` y Start cargaron `main` mostrando `Diego — Score: 0`.
- Destrucción física real de bloques creó el récord de Diego.
- Alex obtuvo una puntuación inferior y no reemplazó a Diego.
- Alex superó el récord con colisiones reales; JSON terminó en `Alex: 101`.
- Una nueva sesión cargó `Best Score: Alex — 101` desde disco.
- Regreso al menú permitió cambiar de jugador.
- Flechas movieron la plataforma de `-2` a `+2`.
- `RestartGame()` creó una nueva instancia, restauró score 0 y 36 bloques y conservó nombre/récord.
- UI capturada y revisada en 1280x720 y 1920x1080.
- Menú: un EventSystem, un DataManager, cero Missing Scripts y todas las referencias asignadas.
- Main: cero Missing Scripts, referencias obligatorias asignadas y consola final sin errores.

## Evidencias

1. `Jr-Programmer-Project/Evidence/Mission_07/01_Simulator_Menu_Color.png`
2. `Jr-Programmer-Project/Evidence/Mission_07/02_Simulator_Transporters_Color.png`
3. `Jr-Programmer-Project/Evidence/Mission_07/03_Simulator_Persistence_New_Session.png`
4. `Data-Persistence-Project/Evidence/Mission_07/04_Breakout_Menu_Name_1280x720.png`
5. `Data-Persistence-Project/Evidence/Mission_07/05_Breakout_Game_Name_Score_Record_1920x1080.png`
6. `Data-Persistence-Project/Evidence/Mission_07/06_Repositories_Commits.png`

## Limitaciones

- La publicación pública en GitHub no se realizó porque requiere autorización separada y autenticación del usuario. No se inventó ninguna URL.
- El lanzamiento/reinicio con Space requiere una comprobación física breve del usuario. Las dos herramientas de inyección no entregaron Space al Input System; las flechas sí se verificaron. La lógica de lanzamiento permanece conectada a Space y el reinicio interno fue comprobado.

