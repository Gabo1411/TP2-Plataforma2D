# Travesía del Slime — Plataformas 2D en Unity (TP N°2 · POO)

Juego de plataformas 2D de avance lateral hecho en **Unity 2022.3 LTS**, siguiendo el diseño del documento *"Travesía del Slime"*.
Un pequeño **Slime verde** se perdió en un bosque corrupto y debe encontrar el **Árbol Madre** para volver a casa, superando a los Hongos Enojados, las Moscas Molestas y al **Sapo Corrupto**.

**Todos los gráficos y sonidos se generan por código** (no hay imágenes ni audios importados): el pixel art se dibuja en un lienzo en memoria (`PixelCanvas`) y los efectos de sonido se sintetizan con ondas.

## Sprite sheets
Los dibujos generados por código, exportados a imágenes (se regeneran con el menú **TP2 ▸ Exportar sprite sheets**):
[jugador](SpriteSheets/jugador.png) · [enemigos](SpriteSheets/enemigos.png) · [objetos](SpriteSheets/objetos.png) · [terreno](SpriteSheets/terreno.png) · [decoración](SpriteSheets/decoracion.png) · [fondos](SpriteSheets/fondos.png)

![Enemigos](SpriteSheets/enemigos.png)

## Cómo abrirlo
1. Abre la carpeta con **Unity Hub** (Unity 2022.3).
2. Abre la escena `Assets/Scenes/Nivel1.unity` (si no existe se crea sola, o con el menú **TP2 ▸ Crear escena del juego**).
3. Presiona **Play**.

## Controles
| Acción | Teclas |
|---|---|
| Mover | `A` / `D` o flechas ← → |
| Saltar (mantener = salto más alto) | `Espacio`, `W` o `↑` |
| Pausa | `Esc` o `P` |
| Menús | flechas o `W` / `S` para elegir, `Enter` para aceptar (o el mouse) |
| Reiniciar (en Perdiste / Victoria) | `R` o el botón en pantalla |

## Cómo se juega
- Tienes **3 corazones**. Un enemigo, las zarzas o el agua quitan uno. Con 0 aparece **"Perdiste"** y puedes reiniciar el nivel.
- **Salta sobre los enemigos** para vencerlos: los comunes caen de **1 golpe**; el **Sapo Corrupto** necesita **3**.
- Junta **Gotas de Rocío**: son tu puntaje.
- La **Fresa Mágica** da **súper salto durante 5 s** (el Slime se vuelve rojo) para llegar a las plataformas secretas.
- La **Baya de Vida** recupera un corazón.
- Las **setas azules** te lanzan muy alto y los **troncos móviles** cruzan el agua.
- Vence al Sapo para revivir el **Árbol Madre** y tócalo para ganar.

## Zonas
| Zona | Nombre | Contenido |
|---|---|---|
| 1 | Borde del Bosque | Carteles de ayuda, Hongos Enojados, primeros saltos sobre agua, primera Fresa Mágica |
| 2 | Bosque Corrupto | Moscas Molestas, zarzas, setas saltarinas, troncos móviles y secretos |
| 3 | Guarida del Sapo | Jefe final y Árbol Madre |

El piso es un **Tilemap con Tilemap Collider 2D** (más `CompositeCollider2D`); las plataformas flotantes son otro Tilemap que se atraviesa desde abajo.

## Requisitos del TP y dónde están

### Programación Orientada a Objetos
| Concepto | Ejemplo en el código |
|---|---|
| **Clases y objetos** | `Player`, `AngryMushroom`, `AnnoyingFly`, `ToadBoss`, `DewDrop`, `MagicStrawberry`, `GameManager`… |
| **Métodos con parámetros y retorno** | `Entity.TakeDamage(int amount, Vector2 hitSource) : bool`, `WorldFactory.CreateMushroom(...) : AngryMushroom` |
| **Encapsulamiento** | La vida es `private` en `Entity` y solo cambia con `TakeDamage` / `Heal`; `GameManager.Score` tiene `private set` |
| **Abstracción** | Clases abstractas `Entity`, `EnemyBase`, `Collectible` y `PowerUp`, con miembros `abstract` (`Behave`, `OnDeath`, `OnCollected`, `Apply`) |
| **Herencia** | `Entity → Player` · `Entity → EnemyBase → AngryMushroom / AnnoyingFly / ToadBoss` · `Collectible → DewDrop` · `Collectible → PowerUp → MagicStrawberry / LifeBerry` |
| **Polimorfismo** | `Behave()` es distinto en cada enemigo (el Hongo patrulla, la Mosca vuela en círculos, el Sapo salta); el Slime llama a `Collect()` o `Interact()` sin saber qué objeto tocó |

### Interfaces (`Assets/Scripts/Interfaces/Interfaces.cs`)
| Interfaz | Implementada por |
|---|---|
| `IDamageable` | `Entity` → el Slime, los enemigos y el jefe |
| `ICollectible` | `Collectible` → Gotas de Rocío, Fresa Mágica y Baya de Vida (todos con `isTrigger`) |
| `IInteractable` | `MotherTree`, `Thorns`, `Water`, `BounceMushroom`, `Sign`, `ZoneTrigger`, `BossArenaTrigger` |
| `IInputSource` | `KeyboardInput` (permite cambiar el teclado por otra fuente sin tocar el `Player`) |

### Interfaz de usuario
Corazones arriba a la izquierda · gotas (puntaje) y tiempo siempre visibles · barra del súper salto · nombre de la zona · barra de vida del jefe · menú principal, historia y pausa · pantallas de **"Perdiste"** y de **victoria** con el puntaje final.

## Estructura
```
Assets/
  Scenes/Nivel1.unity     Escena: solo cámara + GameBootstrap
  Scripts/
    Interfaces/           IDamageable, ICollectible, IInteractable, IInputSource
    Core/                 GameBootstrap, GameManager, Entity (base abstracta), GameInput
    Player/               Player (el Slime)
    Enemies/              EnemyBase (abstracta), AngryMushroom, AnnoyingFly, ToadBoss
    Items/                Collectible, DewDrop, PowerUp, MagicStrawberry, LifeBerry
    World/                LevelBuilder, WorldFactory, Interactables, Hazards, CrystalBarrier, CameraFollow, Ambience
    Generation/           PixelCanvas, PixelFont, SpriteLibrary (dibujos), SoundFx (audio), FX (efectos)
    UI/                   Hud, Screens (menús), UiKit
    Editor/               ProjectSetup (crea la escena), SpriteSheetExporter
```

## Flujo del juego
`GameBootstrap.Awake()` configura la cámara → crea el `GameManager` → `LevelBuilder.Build()` arma el nivel con `WorldFactory` → `Hud.Create()` dibuja la interfaz → `Screens.Create()` muestra el menú.
