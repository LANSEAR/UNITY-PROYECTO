# Aventura Medieval — Documento de diseño (GDD)

## 1. Ficha del juego

| Dato | Información |
|---|---|
| **Título** | Aventura Medieval |
| **Autor/a** | Iván Durán Cores |
| **Género** | Plataformas y puzles |
| **2D / 3D** | 2D |
| **Plataformas** | Windows |
| **Versión de Unity y pipeline** | Unity 6000.5.11f1 — URP (Universal 2D) |
| **Público objetivo y PEGI** | Adolescentes. PEGI 12 (orientativo) |
| **Duración de una partida** | Aproximadamente 5 minutos por nivel; 15 minutos en total |
| **Repositorio** | [GitHub](https://github.com/LANSEAR/UNITY-PROYECTO.git) |
| **Página de itch.io** | Pendiente de crear |

## 2. Concepto

### Resumen

*Aventura Medieval* es un plataformas 2D ambientado en un mundo de fantasía medieval oscura. El jugador avanzará por niveles lineales, superando plataformas, enfrentándose a enemigos y resolviendo pequeños puzles mediante la interacción con objetos y mecanismos del escenario.

### Pilares de diseño

- **Plataformas y movimiento:** ofrecer un recorrido en el que el jugador tenga que saltar, superar obstáculos y desplazarse por escenarios con diferentes alturas.
- **Combate y desafíos:** combinar el avance por los niveles con enfrentamientos contra enemigos y situaciones que requieran habilidad.
- **Puzles integrados:** introducir objetos bloqueados, puertas y mecanismos que el jugador deba comprender y utilizar para continuar.
- **Progresión gradual:** diseñar niveles que introduzcan nuevos desafíos y combinen progresivamente las mecánicas aprendidas.
- **Ambientación medieval oscura:** mantener una estética de fantasía medieval coherente mediante los escenarios, personajes, interfaz, efectos y sonido.

### Referencias

- **Castlevania:** referencia para la ambientación de fantasía oscura y la combinación de plataformas y combate. No se pretende reproducir directamente sus sistemas ni sus niveles.
- **Kirby:** referencia para la estructura de avance lineal, principalmente de izquierda a derecha, con desplazamientos verticales y obstáculos distribuidos a lo largo del recorrido.

### Qué lo hace diferente

El juego buscará combinar un recorrido lineal de plataformas con combates y pequeños puzles integrados en el escenario. Algunos obstáculos impedirán continuar hasta que el jugador encuentre la forma de activar un mecanismo, desbloquear un camino o utilizar correctamente los elementos disponibles.

La intención es que el jugador no se limite a avanzar y derrotar enemigos, sino que también tenga que observar el entorno y pensar cómo superar determinadas situaciones. Asimismo, podrá utilizar esa observación para desbloquear áreas o zonas secundarias y obtener recompensas, fomentando la exploración de los jugadores más curiosos.

La identidad definitiva del juego se concretará cuando se definan sus mecánicas principales y el diseño de los niveles.

## 3. Historia y ambientación

El juego transcurre en un mundo de fantasía medieval oscura cuyo pasado y situación actual no se explicarán directamente al jugador. A lo largo de los niveles, el entorno, los enemigos, los objetos y los elementos arquitectónicos proporcionarán pistas que permitirán interpretar progresivamente qué ha ocurrido en ese mundo.

El protagonista será el personaje controlado por el jugador. Su identidad, su pasado y sus motivaciones concretas están pendientes de definición. Se buscará que su presencia y sus acciones en el mundo contribuyan al misterio, sin depender de largas explicaciones narrativas.

La narrativa será principalmente ambiental, tomando como referencia el enfoque de juegos como *Dark Souls*. La información se transmitirá mediante la composición de los escenarios, los restos de antiguas construcciones, la colocación y el comportamiento de los enemigos, los objetos y posibles inscripciones o interacciones breves.

Los distintos niveles compartirán elementos narrativos y visuales que permitan establecer conexiones entre ellos. El objetivo es que el jugador descubra el contexto del mundo mediante la observación y la exploración, sin recurrir a extensas escenas cinemáticas ni a explicaciones constantes.

La historia concreta y las pistas que aparecerán en cada nivel se definirán durante el diseño de los escenarios.

La ambientación combinará elementos de fantasía medieval oscura con lugares antiguos, ruinas, construcciones olvidadas y elementos misteriosos. La narrativa se transmitirá principalmente mediante el propio escenario, la colocación de objetos, los símbolos, los mecanismos y las conexiones entre los distintos niveles.

## 4. Jugabilidad

### Objetivo

Avanzar por niveles lineales para llegar al final de cada uno y enfrentarse al jefe en el tercer nivel.

### Bucle de juego

1. **Explorar:** observar el escenario y descubrir caminos.
2. **Superar plataformas:** saltar, esquivar obstáculos y alcanzar otras zonas.
3. **Combatir o interactuar:** enfrentarse a enemigos y utilizar objetos del entorno.
4. **Resolver puzles:** comprender mecanismos y desbloquear el avance.
5. **Descubrir pistas y avanzar:** encontrar elementos misteriosos y continuar el recorrido.

### Condiciones de victoria y derrota

- **Victoria:** completar los tres niveles y alcanzar el desenlace del juego.
- **Derrota:** perder toda la salud del protagonista o caer en un peligro mortal.
- **Reintento:** permitir volver a intentarlo desde un punto de control o reiniciar el nivel.

### Progresión

La dificultad aumentará gradualmente a lo largo de los tres niveles. Cada uno tendrá una ambientación propia y planteará nuevos desafíos, combinando las mecánicas que el jugador haya aprendido anteriormente.

- **Nivel 1:** introducción al movimiento, los saltos y las interacciones básicas.
- **Nivel 2:** introducción de nuevos obstáculos, enemigos o mecanismos y puzles más elaborados.
- **Nivel 3:** combinación de las mecánicas anteriores en desafíos más complejos y resolución del recorrido.

La exploración también contribuirá a la progresión narrativa: los escenarios y sus elementos revelarán nuevas pistas sobre el mundo y el protagonista.

## 5. Mecánicas

| Mecánica | Descripción | Control | Nivel en el que aparece |
|---|---|---|---|
| **Combate con espada** | El protagonista puede realizar ataques cuerpo a cuerpo y encadenar un segundo golpe en el prototipo. | Clic izquierdo; clic de seguimiento para el combo | PrototypeLevel (prototipo) |
| **Habilidades mágicas** | El protagonista podrá utilizar habilidades mágicas que servirán para combatir o interactuar con determinados elementos del entorno. Su funcionamiento está pendiente de concretar. | Por definir | Por definir |
| **Bloqueo** | El prototipo permite activar la acción y su animación de bloqueo. Su efecto frente al daño debe comprobarse con un enemigo que ataque. | F | PrototypeLevel (prototipo) |
| **Interacción con mecanismos** | El jugador podrá interactuar con elementos del escenario para resolver puzles y desbloquear caminos. | Por definir | Nivel 1 |
| **Escalada de muros y escaleras** | El personaje puede iniciar la escalada de un muro al pulsar salto en el aire junto a él. En una escalera, puede agarrarse y subir o bajar dentro de su zona de detección. Son mecánicas distintas. | Muro: Espacio en el aire junto al muro. Escalera: W/S o flechas arriba/abajo. | PrototypeLevel (prototipo) |

El movimiento horizontal y el salto constituyen las acciones básicas del plataformas y no se contabilizan como mecánicas adicionales a efectos de la rúbrica.

Las mecánicas opcionales se confirmarán después de comprobar las animaciones disponibles y realizar el prototipo jugable.

## 6. Controles

El prototipo utiliza controles de teclado para el movimiento, el combate y la escalada. Los controles de mando y los de las mecánicas todavía no implementadas están pendientes de definir.

| Acción | Teclado | Mando |
|---|---|---|
| Moverse a izquierda/derecha | A/D o flechas izquierda/derecha | Por definir |
| Subir o bajar escaleras | W/S o flechas arriba/abajo, dentro de la zona de la escalera | Por definir |
| Escalar un muro | Espacio en el aire junto al muro escalable | Por definir |
| Saltar | Espacio | Por definir |
| Correr | Mayús izquierda o derecha mientras se mueve | Por definir |
| Agacharse (fuera de una escalera) | S o flecha abajo | Por definir |
| Deslizarse | Mayús + Ctrl mientras se mueve | Por definir |
| Atacar con espada | Clic izquierdo; otro clic permite solicitar el segundo golpe del combo | Por definir |
| Bloquear | F | Por definir |
| Utilizar habilidad mágica | Sin asignar; mecánica planificada, no implementada en el prototipo | Por definir |
| Interactuar con el entorno | Sin asignar; interacción planificada, no implementada en el prototipo | Por definir |
| Abrir menú de pausa | Sin asignar; menú de pausa no implementado en el prototipo | Por definir |

Los controles de teclado indicados corresponden a la implementación actual del prototipo. Al escalar una escalera, el personaje también la abandona si se mueve horizontalmente, pulsa Espacio o hace clic izquierdo; este último control comparte entrada con el ataque. La asignación para mando queda pendiente de decidir y probar.

Las acciones disponibles en cada momento dependerán de las mecánicas implementadas y de las situaciones del juego.

## 7. Niveles



### PrototypeLevel

Escena de pruebas del personaje y de sus interacciones básicas con el entorno. Incluye suelo, zonas de daño con pinchos, un obstáculo para probar el deslizamiento, un muro escalable, un enemigo de prueba y una escalera con una zona de detección y elementos visuales. Esta escena sirve para comprobar mecánicas de forma aislada y no representa todavía el diseño final del Nivel 1.

### Nivel 1: Las ruinas olvidadas

**Objetivo:** introducir al jugador en el movimiento, los saltos, el combate básico y la interacción con el entorno.

**Ambientación:** una zona de ruinas medievales abandonadas, con restos de construcciones antiguas y elementos que sugieren que allí ocurrió algo en el pasado.

**Desafíos y contenido:**

- Plataformas y desniveles sencillos para familiarizarse con el movimiento.
- Primeros enfrentamientos contra enemigos.
- Un puzle sencillo relacionado con un mecanismo u objeto que bloquea el camino.
- Primeras pistas ambientales sobre el mundo y el protagonista.

**Qué aporta de nuevo:** presenta las acciones fundamentales y establece el tono misterioso del juego.

**Duración aproximada:** 5 minutos.

**Dificultad:** baja, con función introductoria.

**Escena de Unity:** pendiente de definir.

### Nivel 2: La caverna musgosa

**Objetivo:** profundizar en las mecánicas introducidas y plantear desafíos que requieran combinar plataformas, combate e interacción con el entorno.

**Ambientación:** una caverna antigua cubierta de vegetación, con iluminación azulada y elementos naturales y sobrenaturales. Se utilizará como referencia visual el pack *Mossy Cavern*, sujeto a comprobar su compatibilidad estética con el personaje.

**Desafíos y contenido:**

- Plataformas con diferentes alturas y recorridos verticales.
- Obstáculos y enemigos que exijan un uso más cuidadoso de las acciones del protagonista.
- Puzles de entorno o mecanismos que permitan desbloquear el avance.
- Nuevas pistas relacionadas con los elementos misteriosos encontrados anteriormente.

**Qué aporta de nuevo:** amplía los desafíos de plataformas e introduce situaciones que requieren observar el escenario y utilizar las mecánicas aprendidas.

**Duración aproximada:** 5 minutos.

**Dificultad:** media.

**Escena de Unity:** pendiente de definir.

### Nivel 3: El cementerio lunar

**Objetivo:** combinar las mecánicas aprendidas en un último recorrido que conduzca al desenlace del juego.

**Ambientación:** un cementerio de estética gótica, con ruinas de piedra, lápidas, una gran luna y una atmósfera de fantasía oscura. Se utilizará como referencia visual el pack *Free - Hero's Journey - Moon Graveyard*, sujeto a comprobar su compatibilidad con el personaje y los demás recursos.

**Desafíos y contenido:**

- Recorridos de plataformas más exigentes.
- Enfrentamientos que requieran combinar movimiento, espada y habilidades mágicas.
- Un puzle que integre elementos del entorno o mecanismos ya conocidos.
- Pistas finales que permitan interpretar mejor el misterio del protagonista y del mundo.
- Un desenlace al completar el recorrido.

**Qué aporta de nuevo:** combina los desafíos anteriores y ofrece una conclusión a la experiencia jugable y narrativa.

**Duración aproximada:** 5 minutos.

**Dificultad:** media-alta.

**Escena de Unity:** pendiente de definir.

## 8. Personajes y enemigos

### Protagonista

El jugador controlará a un personaje de estética medieval fantástica, representado mediante sprites pixel art y animaciones de movimiento, combate e interacción.

El protagonista podrá desplazarse por los escenarios, saltar, combatir con espada y utilizar habilidades mágicas. También contará con una barra de vida que le permitirá recibir varios golpes antes de ser derrotado.

### Personaje tutorial

En los niveles habrá una rana que funcionará como tutorial andante y explicará distintas cosas al jugador. Su papel, sus diálogos y la forma en la que aparecerá están pendientes de concretar.

### Enemigos

Se buscará variedad de enemigos, como magos, monstruos y ogros, que se irán introduciendo de manera gradual a lo largo de los niveles. La selección definitiva dependerá de los recursos disponibles y del tiempo de desarrollo.

## 9. Interfaz y flujo de pantallas

### Diagrama de flujo

#### Menú principal

- **Jugar:** inicia la partida.
- **Opciones:** abre la configuración.
- **Créditos:** muestra el autor y los recursos de terceros utilizados.
- **Salir:** cierra el juego.

#### Durante la partida

- **Pausa:** detiene temporalmente el juego y muestra el menú correspondiente.
- **Continuar:** reanuda la partida.
- **Opciones:** permite modificar la configuración.
- **Volver al menú principal:** regresa al menú inicial.

#### Al finalizar la partida

- **Victoria:** aparece al completar el juego.
- **Derrota:** aparece cuando el protagonista pierde toda su salud.
- **Volver a jugar:** permite reiniciar la partida o el nivel, según se decida durante el desarrollo.
- **Menú principal:** regresa al menú inicial.

### HUD

- **Barra de vida:** mostrará la salud restante del protagonista y permitirá identificar cuándo está cerca de ser derrotado.
- **Indicaciones de interacción:** mostrarán, cuando sea necesario, qué tecla debe utilizarse para activar mecanismos o interactuar con elementos del escenario.
- **Avisos puntuales:** podrán utilizarse para ofrecer instrucciones breves durante el aprendizaje de las mecánicas.

### Menús

#### Menú de opciones

Estará disponible tanto desde el menú principal como desde el menú de pausa. Permitirá modificar el volumen de la música y el de los efectos de sonido de manera independiente.

Los cambios se aplicarán inmediatamente y los valores se conservarán al cambiar de escena.

Se valorará incorporar otras opciones si el tiempo de desarrollo lo permite.

#### Pantalla de victoria

Aparecerá al completar el último nivel. Indicará que el jugador ha terminado el juego y permitirá volver a jugar o regresar al menú principal.

#### Pantalla de derrota

Aparecerá cuando el protagonista pierda toda su salud. Permitirá volver a jugar o regresar al menú principal.

## 10. Dirección de arte

El juego utilizará una estética 2D de pixel art, con una ambientación de fantasía medieval oscura. Se buscará transmitir misticismo, calma y curiosidad mediante escenarios antiguos, ruinas, cavernas y construcciones abandonadas que sugieran la existencia de una historia oculta.

El protagonista utilizará sprites pixel art con animaciones de movimiento, combate y habilidades mágicas. Los escenarios se construirán principalmente mediante recursos gráficos de terceros, seleccionados por su compatibilidad con la ambientación y el estilo del personaje.

## 11. Sonido y música

*Pendiente de definir.*

## 12. Efectos visuales y *game feel*

*Pendiente de definir.*

## 13. Recursos de terceros

| Recurso | Tipo | Autor | Licencia | Enlace | Dónde se usa |
|---|---|---|---|---|---|
| Por completar | Por completar | Por completar | Por comprobar | Por añadir | Por definir |

## 14. Declaración de uso de IA

*Pendiente de completar. Se documentarán las herramientas de IA utilizadas y para qué se han empleado, de acuerdo con los requisitos del proyecto.*

## 15. Aspectos técnicos

*Pendiente de definir.*

## 16. Diario de desarrollo

#### 2026-10-10 — 1aa03e42 — Initial commit

- **Tareas realizadas:** crear la base del proyecto Unity, añadir la escena inicial, ajustes del proyecto, paquetes, configuración URP 2D y archivos de Git y VS Code.
- **Decisiones tomadas:** no constan en el mensaje ni en los detalles del commit.
- **Problemas encontrados:** no constan.
- **Próximos pasos:** no constan en el commit. El siguiente commit del historial inició el GDD.

#### 2026-10-10 — Elaboración inicial del GDD (registro agrupado hasta 2026-10-17)

**Commits agrupados:**

- `2026-10-10` — `9f27227e` — Comienzo de GDD.
- `2026-10-11` — `ab40d4da` — GDD Continuado.
- `2026-10-13` — `4eace9c4` — Punto 11 completado.
- `2026-10-17` — `1ec56182` — GDD Formateado.

- **Tareas realizadas:** se creó la estructura inicial del documento y se desarrollaron la ficha, el concepto, los pilares y las referencias. Después se ampliaron la historia y ambientación, el objetivo y bucle de juego, la victoria y derrota, la progresión, las mecánicas, los controles y la descripción de los tres niveles. También se añadieron el protagonista, el personaje tutorial, los enemigos, el flujo de pantallas, el HUD, los menús y la dirección de arte. El último commit reorganizó y formateó el contenido.
- **Decisiones tomadas:** el GDD dejó documentada como propuesta una aventura 2D de plataformas y puzles, de fantasía medieval oscura, con avance lineal por tres niveles y narrativa principalmente ambiental. Se anotaron Castlevania, Kirby y Dark Souls como referencias. El historial no explica la motivación de estas propuestas.
- **Problemas encontrados:** los commits no registran problemas. El título `Punto 11 completado` no coincide claramente con el diff: ese commit amplió personajes, interfaz y dirección de arte; el apartado actual de sonido y música sigue pendiente.
- **Próximos pasos:** según el GDD al terminar este grupo de commits, quedaban por definir sonido y música, efectos visuales y *game feel*, recursos de terceros, declaración de uso de IA y aspectos técnicos. También quedaban por probar los controles y el prototipo.

*Registro reconstruido a partir de los cambios de Git y del GDD resultante; los motivos, problemas y próximos pasos que no aparecen allí se indican como no registrados o pendientes.*

#### 2026-10-18 — Prototipo de personaje y primeros movimientos (registro agrupado hasta 2026-10-26)

**Commits agrupados:**

- `2026-10-18` — `1cbd7ccb` — Nivel Prototipo.
- `2026-10-19` — `a1e9cf20` — Añadido Crouch.
- `2026-10-19` — `665459bd` — Corregidos walk y run.
- `2026-10-21` — `a51bd50e` — Añadido Salto.
- `2026-10-23` — `2870c872` — Ataque derecho corregido.
- `2026-10-23` — `046e3917` — Ataque derecho corregido.
- `2026-10-23` — `2f153e84` — Ataque derecho corregido_.
- `2026-10-25` — `de92656d` — Corregido Correr.
- `2026-10-26` — `8455d17f` — Ataque Corregido.

- **Tareas realizadas:** se creó `PrototypeLevel` con el jugador, su escena y el Animator inicial, además de la base de movimiento. Se añadieron las animaciones de agacharse, caminar, correr y deslizarse, y se ajustó el movimiento para distinguir estados y dirección. Después se incorporaron la detección del suelo y el salto, junto con la primera animación de ataque. Varios commits ajustaron el nombre y la ruta de los estados de ataque, el Animator y la forma de finalizar el ataque. Finalmente se añadieron animaciones para un segundo golpe y código para solicitar y ejecutar un combo.
- **Decisiones tomadas:** el prototipo utiliza `Rigidbody2D` para el movimiento y parámetros del Animator para coordinar las animaciones. El código documenta Espacio para saltar, Mayús para correr, Ctrl durante la carrera para deslizarse y clic izquierdo para atacar; se crearon animaciones orientadas a ambos sentidos. Git no registra por qué se eligieron estos controles ni los motivos concretos de cada ajuste del Animator.
- **Problemas encontrados:** los mensajes repetidos “Ataque derecho corregido” no describen qué fallaba originalmente. El commit `de92656d`, titulado “Corregido Correr”, añade principalmente recursos y clips del segundo ataque; el título no coincide claramente con el diff. No constan errores concretos ni pruebas realizadas.
- **Próximos pasos:** reconstruido retrospectivamente a partir de los commits posteriores: el `2026-10-26` (`6c0f8755`) corrigió colisiones del personaje y el `2026-10-28` (`3aff9f8e`) añadió un obstáculo para probar el deslizamiento junto con la escalada de muros. El historial no indica si estas tareas ya estaban previstas al cerrar este grupo.


#### 2026-10-26 — Ajustes y nuevas mecánicas del prototipo (registro agrupado hasta 2026-11-15)

**Commits agrupados:**

- `2026-10-26` — `6c0f8755` — Fix: Colisiones Personaje.
- `2026-10-28` — `3aff9f8e` — Add: Muro Deslizamiento.
- `2026-10-30` — `19843343` — Fix: arreglado enganche en muro.
- `2026-10-30` — `96f8977c` — Fix: pulido el enganche.
- `2026-11-01` — `13359aa0` — Add: segunda pared escalable.
- `2026-11-01` — `84e1d811` — Add: Enemigo Prueba.
- `2026-11-15` — `4b5c405e` — Add: Agente CODEX.
- `2026-11-15` — `e9ca08b4` — Add: Escalera con animación.

- **Tareas realizadas:** se ajustaron las colisiones del personaje y se añadieron animación de bloqueo y pinchos al prototipo. Se implementó la escalada de muros y se revisó el enganche en varios commits; después se añadió otra pared escalable. Se incorporó un enemigo de prueba con animaciones de reposo y muerte, vida y recepción de daño. También se añadieron `AGENTS.md`, las skills del proyecto y un informe de auditoría, junto con configuración del paquete Unity AI Assistant. Por último, se incorporó la escalada de escaleras con su script, animación y zona visual y de detección en `PrototypeLevel`.
- **Decisiones tomadas:** los cambios reutilizaron los componentes, scripts y Animator existentes para añadir mecánicas al prototipo. La escalada de muros y la de escaleras quedaron separadas. Git no registra la motivación de las decisiones de diseño ni los criterios para elegir los valores de física.
- **Problemas encontrados:** los títulos de los commits de corrección indican ajustes de colisiones y del enganche al muro, pero no describen el síntoma original. Los mensajes de Git no documentan errores concretos ni resultados de pruebas.
- **Próximos pasos:** el historial no incluye una lista explícita. Quedaba pendiente comprobar en el Editor las colisiones, el daño, el enemigo, la escalada de muros y la subida y bajada por la escalera, además de confirmar las animaciones y la salida de la escalada.



## 17. Pruebas con jugadores

*Pendiente de completar durante las pruebas del prototipo y del juego.*

## 18. Postmortem

*Pendiente de completar al finalizar el proyecto, indicando qué ha funcionado, qué problemas han surgido y qué se mejoraría en una futura versión.*
