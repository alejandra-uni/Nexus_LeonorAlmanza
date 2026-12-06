# Misión 02 — Datos de prueba y lista para el evaluador

**Sin usuarios ni contraseñas reales.**

## Cadetes ficticios

| Perfil | Edad | Uso |
|---|---:|---|
| CadeteQA1 | 20 | Probar creación, guardado y reanudación |
| CadeteQA2 | 21 | Probar partidas independientes y eliminación |

Se crean desde el menú **Nueva partida**. Son perfiles del videojuego, no usuarios SQL.

## Casos mínimos

- [ ] Ejecuté el archivo `NexusGame.exe` del artefacto portátil sin Visual Studio ni SQL Server.
- [ ] Creé el perfil CadeteQA1.
- [ ] Entré a una realidad, recogí recursos y guardé con F5.
- [ ] Cerré el juego y reanudé la partida sin perder progreso.
- [ ] Creé CadeteQA2; ambos perfiles aparecieron.
- [ ] Eliminé CadeteQA2 y CadeteQA1 permaneció.
- [ ] Usé inventario, combate, portales y rescate.
- [ ] **Prueba académica:** repetí guardado y reanudación activando `NEXUS_STORAGE=SQL` con SQL Server configurado.

Anota fecha, resultado observado y capturas en [el plan QA](../REPOSITORIO%20ALMANZA/NEXUS_Windows%20Forms/QA/PRUEBAS_RC1.md) o abre un Issue.

## Privacidad

No subas `partidas.json` personal, contraseñas, credenciales ni capturas con datos privados. La ruta local de guardado es `%LOCALAPPDATA%\NEXUS\partidas.json`.
