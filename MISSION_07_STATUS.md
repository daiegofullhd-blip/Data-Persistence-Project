# Mission 7 Status

Última actualización: 2026-11-30 (America/Mexico_City)

## Proyectos

- `C:\Users\darkcubit\Documents\unity\Create with code\Jr-Programmer-Project`
- `C:\Users\darkcubit\Documents\unity\Create with code\Data-Persistence-Project`
- Unity: `6000.3.8f1`

## Fases

| Fase | Estado | Resultado |
| --- | --- | --- |
| 0. Auditoría | VERIFIED | Unity 6.3, Git CLI, Unity Pipeline y recursos oficiales localizados. |
| 1. Git Jr | VERIFIED | Repositorio independiente, `.gitignore` Unity y commit inicial real. |
| 2. Proyecto original Jr | VERIFIED | 2 Resource Piles, 3 Transporters, producción 0.5/s, selección, orden, carga y ciclo de transporte comprobados. |
| 3. Flujo Jr | VERIFIED | `Menu` índice 0, `Main` índice 1; Start, Back y Exit probados con interacción real. |
| 4. Persistencia entre escenas | VERIFIED | Singleton sin duplicados y color aplicado sólo a los 3 montacargas. |
| 5. Persistencia entre sesiones | VERIFIED | `savefile.json`, Save/Load/Exit y nueva sesión real comprobados. |
| 6. Preparación misión 8 | VERIFIED | Arquitectura, recursos, NavMesh, UI y clases originales conservados. |
| 7. Git Breakout | VERIFIED | Repositorio independiente y commit inicial real. |
| 8. Menú Breakout | VERIFIED | TMP InputField, Start, Best Score, Exit y un EventSystem funcional. |
| 9. Nombre entre escenas | VERIFIED | Diego y Alex introducidos en partidas consecutivas; nombre visible con score. |
| 10. High score JSON | VERIFIED | Puntos por destrucción física, menor score no reemplaza, mayor score sí y persiste en nueva sesión. |
| 11. UI y reinicio | VERIFIED | 1280x720 y 1920x1080, regreso al menú, flechas y `RestartGame()` verificados. |
| 12. Control de versiones | VERIFIED | Commits locales y estados limpios comprobados. Repositorio público creado y rama `main` publicada en GitHub. |
| 13. QA final | VERIFIED | Cero errores de compilación/consola, cero Missing Scripts y referencias obligatorias asignadas. |
| 14. Evidencias/reporte | VERIFIED | Exactamente seis PNG y reporte final creados. |

## Commits

### Jr-Programmer-Project

- `88ab200` Initial commit: Unity starter project
- `5a7e906` Implement menu and main scene flow
- `0ad70a0` Implement color persistence between scenes
- `9d8d7a6` Implement JSON color persistence between sessions

### Data-Persistence-Project

- `79f711e` Initial commit: starter breakout game
- `90cdff6` Add player name and scene data persistence
- `1dda179` Implement persistent high score using JSON
- `57546ee` Add Mission 7 report and evidence

## Prueba pendiente del usuario

- Pulsar físicamente `Space` una vez en `main` para confirmar lanzamiento y otra vez en Game Over para confirmar reinicio por teclado. Pipeline y SendInput no entregaron esa tecla a Unity, aunque las flechas sí funcionaron. La lectura de Space usa `Keyboard.current.spaceKey.wasPressedThisFrame` y `RestartGame()` fue comprobado directamente.

## Publicación

- Repositorio público: `https://github.com/daiegofullhd-blip/Data-Persistence-Project`
- Rama predeterminada: `main`.
- Remoto local: `origin`.
- Publicación comprobada el 2026-11-30 después de recibir autorización explícita.

