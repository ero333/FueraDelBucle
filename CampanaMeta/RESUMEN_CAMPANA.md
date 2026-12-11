# Campaña de Meta — Fuera del Bucle Mejorado (experimento PHASE)

Estado al 6/12/2026:
- **Juego v2 publicado** en itch.io: https://fueradelbucle.itch.io/fuera-del-bucle-mejorado
- **Campaña en BORRADOR** en el Administrador de anuncios (cuenta 3525981534243137, portfolio «Fuera del Bucle Mejorado»), con la URL ya cargada en los 4 anuncios. No se publicó ni se gastó nada.

## Sitio nuevo (itch.io)

| | Original (taller4.itch.io/fuera-del-bucle) | Versión mejorada |
|---|---|---|
| Página | Cuenta de la cátedra | Cuenta «FueraDelBucle»: `fueradelbucle.itch.io/fuera-del-bucle-mejorado` |
| Marco del juego | 980×620, botón «Run game», pantalla completa | **960×600** (la resolución exacta del juego, así no quedan franjas negras arriba y abajo), botón «Run game», pantalla completa |
| Descripción | Historia + controles + créditos | **La misma historia y los mismos controles** (incluida la línea «P para activar phase, con tal de atravesar paredes», igual que el original) + un párrafo «Versión mejorada» que explica que es para el trabajo final de Taller IV y enlaza al original para los créditos |
| Build | WebGL sin compresión, sin pixel | WebGL sin compresión (igual), **con el pixel** 1476228580491990 y Unity Analytics del proyecto «Fuera del Bucle v2» |
| Portada | Arte con fondo de 123RF | Arte del equipo con el título (`Assets/propuestas itch.io/Ilustración_sin_título 9.jpg`), sin marcas de agua |
| Tráiler | YouTube hJE1S5xYsNg | El mismo |
| Aviso de IA | «No generative AI was used» | **«AI Assisted»**: el código, un sonido, una textura y textos nuevos se hicieron con Claude. El original sí era sin IA; en esta versión decir lo contrario no sería cierto |

Comprobado en la copia alojada en itch.io:
- el juego carga y muestra el menú;
- el pixel manda PageView;
- Unity Analytics conecta con el proyecto v2 («production»);
- itch.io comprime el código al servirlo (60 → 17 MB).

La carga completa son unos 176 MB y tarda alrededor de 2 minutos con una conexión normal, igual que el original.

Archivos del build: `Builds/WebGL_v2/` y el zip que pide la entrega, `Builds/FueraDelBucleMejorado_WebGL.zip` (168 MB). La carpeta `Builds/` está en `.gitignore`.

## Configuración de la campaña

| | Campaña anterior (16–30/11/2026, cátedra) | Campaña nueva (borrador) |
|---|---|---|
| Objetivo | Resultado medido: «visitas a la página de destino» | **Tráfico → maximizar visitas a la página de destino** |
| Presupuesto | $105.000 ARS total | **$9.800 ARS total** (a nivel conjunto de anuncios). Con impuestos (~53 %) da unos $14.990: el tope de Giuliano es $15.000 en total |
| Fechas | 14 días | **9/12/2026 09:00 → 15/12/2026 09:00** (6 días). Se pueden correr al publicar |
| Países | AR, EC, MX, PE, PY, UY, VE | **Los mismos 7** |
| Edad / idioma | 18+, español | **18+, Español (todos)** |
| Público | Advantage+ | Advantage+ sin intereses (igual) |
| Dispositivos | No figura en el informe | **Solo computadora**, solo Facebook |
| Página | Out Of The Bounds | **Fuera del Bucle Mejorado** |
| Destino | taller4.itch.io/fuera-del-bucle | **fueradelbucle.itch.io/fuera-del-bucle-mejorado** (enlace visible `fueradelbucle.itch.io`) |
| Pixel | — (el build original no tiene pixel) | **Fuera Del Bucle V2 (1476228580491990)**, más UTM `utm_campaign=fdb_mejorado_phase&utm_content={{ad.name}}` |
| Botón | Jugar | **Más información** («Jugar» no existe en el objetivo Tráfico) |

## Anuncios (4)

| Anuncio | Pieza | Texto principal / título | Por qué |
|---|---|---|---|
| Trailer | Tráiler oficial (YouTube hJE1S5xYsNg), 1080p | «Mirá el tráiler oficial…» / «Enfrentá a los guardianes y rompé las reglas.» | El más eficiente: CTR 10,13 %, $17,22 por visita |
| Glitch y Patch | Ilustración (sacada del informe, agrandada a 1080 px) | «Las plataformas se derrumban…» / «Saltá sin dudar, esquivá la mirada del coloso…» | El que más visitas trajo (2.615), CTR 7,64 % |
| GlitchBoton | Ilustración (sacada del informe, agrandada a 1080 px) | «Un solo botón puede cambiarlo todo…» / «Saltá, esquivá a los guardianes y demostrá tus reflejos. ¿Te animás a presionarlo?» | CPC más bajo ($15,40), con poco volumen: se le da otra oportunidad |
| Video Salí del Bucle | **Video nuevo**, 15 s, 4:5 (1080×1350): jugabilidad de los niveles 7 a 10 (sacada del video promo del equipo) + planos del tráiler, con luz roja que titila al ritmo de la alarma del principio | «¿Podés salir del bucle?…» / «Enfrentá a los guardianes y rompé las reglas.» | El video fue el formato que mejor rindió; versión con gancho en el primer segundo y apta para ver sin sonido |

- **Textos:** los de la campaña anterior. Ninguno menciona PHASE ni su tecla.
- **PHASE en el video (decisión de Giuliano, 8/12):** el video muestra dos tomas cortas en las que el personaje usa PHASE (nivel 7: dos disparos lo atraviesan; nivel 9: cruza una puerta y esquiva un disparo). No hay texto que la explique ni se usan tomas de la práctica del nivel 6. En el HUD se ve el ícono de PHASE con «[P]», el mismo que aparece en todos los niveles. Hay que declararlo en el informe, porque parte del público puede llegar sabiendo que la habilidad existe.

Tomas del video (todas del archivo `VIDEO PROMO - audio corregido.mp4`):

| Tiempo en el anuncio | Nivel | Qué hace el personaje | Tiempo en el promo |
|---|---|---|---|
| 0–2,37 s | 7 | Salta, entra en PHASE y lo atraviesan dos disparos | 26,10–28,47 s |
| 2,37–4,17 s | 8 | Salta por encima de la araña y arranca otro salto | 23,10–24,90 s |
| 4,17–6,6 s | 9 | Sigue el salto, cruza la puerta con PHASE y el Repeater le dispara | 38,88–41,31 s |
| 6,6–8,4 s | 10 | El jefe estira la mano y aparece su cabeza | 51,62–53,42 s |

Después siguen los planos del tráiler: «UN ERROR…», el arte y el logo, que queda fijo hasta el último cuadro.

Links públicos (Drive, «cualquier persona con el enlace»), puestos en la sección 4.5 del Documento Final:
- Video «Salí del Bucle»: https://drive.google.com/file/d/1QaYSH1WbcccnPAoJQRE735cIuXjtMbLG/view
- Tráiler: https://drive.google.com/file/d/1AuvqSLUoF0PmgSg-S72JtE2lEpqeYatF/view

En el borrador de Meta (8/12), el anuncio «Video Salí del Bucle» ya usa `Video_SaliDelBucle_4x5_v2.mp4`. Los textos son los mismos y las 5 mejoras automáticas siguen apagadas. No se publicó nada. La miniatura la eligió Meta: es el primer cuadro, con la luz roja. La versión anterior, con los niveles 1 y 2, quedó como respaldo en `trabajo/video/Video_SaliDelBucle_4x5_v1_niveles1-2.mp4`.
- **Mejoras automáticas de Meta** (IA, animación, brillo, efectos de video, cambio del botón): apagadas en los 4 anuncios (0 de 5). Solo quedó prendida «Comentarios relevantes».
- **Sugerencias de Meta que no se aplicaron:** los enlaces que sacó del menú de itch.io y las imágenes generadas con IA. No se usan si no se aceptan.

## Cambios respecto de la campaña anterior y por qué

1. **Solo computadora.** El juego se juega con teclado y desde el celular nadie puede llegar al nivel 6. Así cada visita puede jugar y dejar datos para el experimento. Cada clic sale más caro, pero son visitas útiles.
2. **Pixel de la versión nueva y UTM** en todos los anuncios, para separar este tráfico.
3. **Video nuevo**, con jugabilidad real y un gancho rápido.
4. **Se sacó «Portada»**: el fondo binario de esa ilustración tiene marcas de agua de 123RF (imagen de stock sin licencia), y no conviene usarla en un anuncio pago.

## Ojo al comparar con la campaña original

- **«Visitas a la página de destino» no se mide igual.** El build original no tenía pixel. En el nuevo, el pixel está dentro del juego, así que solo se dispara cuando alguien aprieta «Run game». En esta campaña, una «visita» equivale a alguien que arrancó el juego.
  - Para comparar costos entre campañas, usá **clics en el enlace (CPC)**.
  - Para jugadores, usá **Unity Analytics**.
- **Control a las 24–48 h de lanzada.** Si hay clics pero las visitas a la página quedan en 0, cambiá la meta del conjunto a «Maximizar clics en el enlace». Puede pasar si Meta no logra atribuir el pixel que corre dentro de itch.io.
- **LevelStart.** En la campaña original estaba contado de menos (el bug al volver al menú, ya arreglado en v2). Para el completado por intento usá `LevelComplete / (LevelComplete + GameOver)`, que es como se calculó el 4 % del abstract.
- **Solo computadora.** Mencionalo al comparar cantidades de jugadores entre campañas.

## Presupuesto y duración

- **Tope de Giuliano: $15.000 en total, impuestos incluidos.** Pagando Meta con tarjeta desde Argentina se suman:
  - IVA 21 % (RG 4240);
  - percepción 30 % a cuenta de Ganancias (RG 5617/2024), que se puede pedir de vuelta a ARCA;
  - Ingresos Brutos, alrededor de 2 % según la provincia.

  En total son ~51–53 %. $9.800 × 1,53 ≈ $14.990.
- **Meta pide un mínimo de ~$1.607 por día.** Con $9.800 entran como máximo 6 días; 7 días necesitarían $11.251.
- **Si se paga de una forma que solo cobra IVA, o si se descuenta la percepción del 30 % porque es recuperable,** el presupuesto puede subir a ~$12.000 y alcanzan 7 días.
- **La guía del TP final no fija una duración.** Pide que la campaña sea «lo más grande posible» y que la cantidad de jugadores «no debe ser muy chica respecto a la cantidad original». El antecedente de la materia con un monto parecido es la campaña del TP2: 1 semana y $13.000.
- **La muestra va a ser mucho más chica que la original.** La original gastó $104.234 y tuvo unos 5.500 clics. Con $9.800, a un costo por clic parecido, serían del orden de 300 a 500 clics, todos de computadora. En el informe hay que mostrar la cantidad de jugadores como porcentaje de la original, como pide la guía.

## Falta antes de publicar

1. ~~Crear el evento `PhaseTutorial` en Unity Analytics~~ **Hecho (6/12):** está creado y activado en el proyecto v2, con `section`, `time`, `selfDodge`, `help` y `recharge`, todos Integer. Los 6 envíos de las pruebas de antes se habían descartado.
2. **OK de Giuliano para publicar** ($9.800 + impuestos ≈ $15.000, del 9/12 al 15/12), después de mostrarle todo al profesor.
3. **Al publicar,** en «Revisar y publicar» tildá **solo esta campaña**. Hay otro borrador viejo en la cuenta («Campaña de prueba 2», con errores).
4. **Repositorio público:** la guía pide un repo público en GitHub con la versión modificada y su link en el informe. Los cambios del juego todavía no están commiteados ni subidos.
