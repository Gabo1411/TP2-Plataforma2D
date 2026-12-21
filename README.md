# Travesía del Slime — Plataformas 2D en Unity (TP N°2 · POO)

Juego de plataformas 2D de avance lateral hecho en **Unity 2022.3 LTS**, siguiendo el diseño del documento *"Travesía del Slime"*.
Un pequeño **Slime verde** se perdió en un bosque corrupto y debe encontrar el **Árbol Madre** para volver a casa, superando a los Hongos Enojados, las Moscas Molestas y al **Sapo Corrupto**.

**Todos los gráficos y sonidos se generan por código** (no hay imágenes ni audios importados): el pixel-art se dibuja en un lienzo en memoria (`PixelCanvas`) y los efectos de sonido se sintetizan con ondas.

## Cómo abrirlo
1. Abrir la carpeta con **Unity Hub** (Unity 2022.3.x).
2. Abrir la escena `Assets/Scenes/Nivel1.unity` (si no existe se crea sola, o con el menú **TP2 ▸ Crear escena del juego**).
3. Presionar **Play**.

## Controles
| Acción | Teclas |
|---|---|
| Mover | `A` / `D` o flechas ← → |
| Saltar (mantener = salto más alto) | `Espacio`, `W` o `↑` |
| Reiniciar nivel (en Perdiste / Victoria) | `R`, `Enter` o el botón en pantalla |

## Cómo se juega
- Tenés **3 corazones**. Si chocás con un enemigo perdés uno; con 0 aparece **"Perdiste"** y el nivel se **reinicia solo a los 6 segundos** (o antes con `R`, `Enter` o el botón).
- **Saltá sobre los enemigos** para vencerlos: los comunes mueren de **1 golpe**; el **Sapo Corrupto** necesita **3**.
- Juntá **Gotas de Rocío**: el puntaje es la cantidad de gotas recolectadas.
- La **Fresa Mágica** da **super salto durante 5 s** (el slime se vuelve rojo). Sirve para llegar a las plataformas altas con gotas secretas.
- Llegá al **Árbol Madre** (en la Zona 3, se reaviva al vencer al Sapo) para ganar.

## Mapa (nivel único de ~460 metros, 3 zonas con nombre en pantalla)
| Zona | Nombre | Contenido |
|---|---|---|
| 1 | Borde del Bosque | Inicio. Solo Hongos Enojados; enseña a moverse y saltar |
| 2 | Bosque Corrupto | Desniveles, plataformas, Moscas Molestas (aparecen desde acá) y más Hongos |
| 3 | Guarida del Sapo | Jefe final: **Sapo Corrupto** y el **Árbol Madre** |

El nivel se arma con *secciones* reutilizables (pradera, escaleras, cadena de plataformas, valle, torre secreta, vuelo de moscas) en LevelBuilder.cs, así que su largo se ajusta fácil para acercarse a los ~5 minutos por partida. Tiene 21 Hongos, 16 Moscas, 246 Gotas y 4 Fresas Mágicas.

El piso y las paredes son un **Tilemap con Tilemap Collider 2D** (más `CompositeCollider2D`); las plataformas flotantes son otro Tilemap atravesable desde abajo.

## Requisitos del TP y dónde están

### Programación Orientada a Objetos
| Concepto | Ejemplo en el código |
|---|---|
| **Clases y objetos** | `Player`, `AngryMushroom`, `AnnoyingFly`, `ToadBoss`, `DewDrop`, `MagicStrawberry`, `GameManager`… |
| **Métodos con parámetros y retorno** | `Entity.TakeDamage(int amount) : bool` (y la sobrecarga con `Vector2 hitSource` para el retroceso), `WorldFactory.CreateMushroom(parent, pos, left, right) : AngryMushroom` |
| **Encapsulamiento** | La vida es `private` en `Entity` y solo cambia con `TakeDamage`/`Heal`; `GameManager.Score` tiene `private set`; el `Player` expone solo propiedades de lectura (`SuperJumpTimeLeft`, `IsDead`…) |
| **Abstracción** | Clases abstractas `Entity`, **`EnemyBase`**, `Collectible`, `PowerUp` con miembros `abstract` (`Behave`, `OnDeath`, `OnCollected`, `Apply`) |
| **Herencia** | `Entity → Player` · `Entity → EnemyBase → AngryMushroom / AnnoyingFly / ToadBoss` · `Collectible → DewDrop` · `Collectible → PowerUp → MagicStrawberry` |
| **Polimorfismo** | `EnemyBase.Behave()` se comporta distinto: el Hongo patrulla entre dos puntos, la Mosca vuela en círculos y el Sapo salta muy alto; `ICollectible.Collect()` actúa distinto según el objeto |

### Interfaces (`Assets/Scripts/Interfaces/Interfaces.cs`)
| Interfaz | Implementada por |
|---|---|
| `IDamageable` | `Entity` → el Slime, los enemigos y el jefe |
| `ICollectible` | `Collectible` → Gotas de Rocío y Fresa Mágica (todos con `isTrigger = true`) |
| `IInteractable` | `MotherTree` (meta), `ZoneTrigger`, `BossArenaTrigger` |

### UI
Corazones arriba a la izquierda · contador de gotas (puntaje) siempre visible · **barra** con el tiempo restante del super salto · nombre de zona en pantalla · barra de vida del jefe · pantalla **"Perdiste"** con botón de reinicio · pantalla de **victoria** al llegar al Árbol Madre con el puntaje final.

## Estructura
```
Assets/
  Scenes/Nivel1.unity          Escena: solo cámara + GameBootstrap
  Scripts/
    Interfaces/                IDamageable, ICollectible, IInteractable
    Core/                      GameBootstrap, GameManager, Entity (base abstracta), GameInput
    Player/                    Player (el Slime)
    Enemies/                   EnemyBase (abstracta), AngryMushroom, AnnoyingFly, ToadBoss
    Items/                     Collectible, DewDrop, PowerUp, MagicStrawberry
    World/                     WorldFactory (Tilemaps), LevelBuilder, Interactables, CameraFollow, ParallaxLayer, Solid
    Generation/                PixelCanvas, SpriteLibrary (sprites), SoundFx (audio), FX (partículas)
    UI/                        Hud (interfaz creada por código)
    Editor/                    ProjectSetup (crea la escena)
```

## Flujo del juego
`GameBootstrap.Awake()` configura la cámara → crea `GameManager` → `LevelBuilder.Build()` arma fondo, Tilemaps, gotas, fresas, enemigos, Árbol Madre y arena del jefe con `WorldFactory` → `Hud.Create()` dibuja la interfaz.
