# MAPA DE BITS · Generador de pantallas para Unity

Genera prefabs de Canvas uGUI a partir del montaje y los sprites de cada provincia. Admite el menú principal con el icono del mapa, las pantallas de victoria y derrota con el reparto V20, el HUD lateral V16, el cenital V18 y el HUD V05 con sus controles V13 opcionales. El proyecto necesita el paquete Unity UI (com.unity.ugui).

1. Extrae el importador en Assets y conserva su carpeta Editor. Si ya tienes una versión anterior, sustituye los dos archivos .cs en sus ubicaciones actuales para conservar los .meta y las referencias de los prefabs. Usa una instalación por proyecto.
2. Copia a Assets la carpeta de la provincia con 15_HUD_Emblemas_V16 para el lateral o 17_HUD_Cenital_Emblemas_V18 para el cenital. Conserva el nombre de la carpeta de montaje y sus subcarpetas Sprites y Fuentes. Para el lateral V05, copia 01_Pantallas y, opcionalmente, 12_Controles_V13.
3. En Project, selecciona Montaje_Canvas.json dentro de la versión elegida. En el menú contextual, usa **MAPA DE BITS → Generar HUD Canvas**. Cada ejecución crea una copia independiente en Assets/MapaDeBitsPrefabsGenerados.
4. Coloca el prefab bajo el Canvas del juego. En Canvas Scaler, selecciona Scale With Screen Size, resolución de referencia 1920 × 1080 y Match ajustado hacia Width. Puedes situar el prefab dentro de un contenedor de zona segura. Para los botones usa el EventSystem y el módulo de entrada del juego.

Los paneles, emblemas y contadores se montan como Image y los rótulos como Text de uGUI con Bangers y Source Sans Pro. Los botones tienen Sprite Swap. Las cartelas decorativas y las etiquetas tienen Raycast Target desactivado. El HUD se superpone al nivel que renderiza la cámara.

## Generar y conectar el menú principal

1. Copia a Assets **01_Pantallas** de la provincia con el montaje actualizado y sus subcarpetas. Selecciona **Montaje_Canvas.json** y usa **MAPA DE BITS → Generar Menú Principal**.
2. Coloca el prefab Menu de **Assets/MapaDeBitsPrefabsGenerados** bajo el Canvas del juego. En Cádiz, el fondo de la plaza, Manolo y los cuatro componentes quedan en capas independientes.
3. Usa **Boton** para conectar las acciones jugar, continuar_nivel, cenital, configuracion, creditos y mapa. El mapa es un botón sin texto visible. **NombreAccesible("mapa")** devuelve «Volver al mapa» para el sistema de accesibilidad del proyecto.
4. Llama a **ConfigurarMenu** al mostrar el menú y cuando cambie el estado. Pasa si hay partida para continuar, si el cenital está desbloqueado y si se ha obtenido el logro. El método actualiza los botones, el candado y el logro. El menú arranca con estas tres condiciones desactivadas.
5. Si el juego usa mando, puedes dar foco a **Boton("jugar").Select()** al abrir el menú. El prefab usa navegación vertical.

## Generar y conectar victoria y derrota

1. Copia a Assets **01_Pantallas** de la provincia con el montaje actualizado y sus subcarpetas. Selecciona **Montaje_Canvas.json** y usa el menú contextual **MAPA DE BITS → Generar Victoria y Derrota**.
2. Los prefabs se guardan en **Assets/MapaDeBitsPrefabsGenerados**. Coloca cada instancia bajo el Canvas del juego y actívala al finalizar la partida. El fondo, los personajes, el velo y los controles conservan el orden del montaje. La composición mantiene sus proporciones y se centra con franjas negras cuando cambia la relación de aspecto.
3. Usa **Boton** para conectar las acciones reintentar, menu, mapa y cenital según la pantalla. Para el mando, selecciona el botón inicial con Select al abrir la pantalla. Los botones tienen navegación horizontal.
4. Usa **CambiarTexto** con causa en derrota y con resumen_1_valor y los demás identificadores en victoria. El botón cenital empieza desactivado. Habilítalo cuando el estado del juego confirme el desbloqueo. En Sevilla, usa **MostrarElemento** con foto_album_1 a foto_album_5 para el final con el álbum completo.

## Conectar el prefab

El componente MapaDeBitsHudCanvas usa los identificadores del JSON. En el HUD cenital, usa CambiarTexto con objetivo para actualizar la instrucción y con los identificadores valor_ correspondientes para actualizar los indicadores. En Huelva, CambiarRelleno actualiza aire. En Sevilla, actualiza ruido y pasa true en el tercer argumento cuando corresponda activar la alerta. La acción pausa se obtiene con Boton("pausa"). El prefab cenital arranca con los valores de la vista de inicio.

En el HUD lateral V16, CambiarRelleno actualiza etapa_progreso y, en Sevilla, ruido. CambiarVariante actualiza los iconos y las fotos. En las ranuras foto_slot_1 a foto_slot_5, el índice 0 indica pendiente y el 1 indica recogida. En Huelva, usa CambiarGradoContaminacion con el índice de grado.

En V16, el grupo táctil empieza oculto. Actívalo con MostrarControlesTactiles. Busca los botones por su acción con Boton, por ejemplo pausa o Foto. Conecta el joystick visual, las acciones y los eventos de pulsación y liberación al sistema de entrada del juego. Sustituye los valores de la maqueta por los datos de partida.
