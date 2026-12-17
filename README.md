# Practica10_Animación
Este es el repositorio de la práctica de Sensores. En ella se usan los sensores del móvil (acelerómetro, brújula y GPS, entre otros) para mostrar sus valores y para controlar un personaje.

## Scripts

- [`ActivacionSensores.cs`](Scripts/ActivacionSensores.cs): activa los sensores y muestra sus valores en pantalla.
- [`ControlSensores.cs`](Scripts/ControlSensores.cs): controla el personaje con los sensores.
- [`SeguimientoCamara.cs`](Scripts/SeguimientoCamara.cs): hace que la cámara siga al personaje.

## Ejercicio 1: Mostrar los sensores

Los sensores del móvil vienen apagados, así que primero hay que encenderlos con `InputSystem.EnableDevice`. Al cerrar, se apagan con `InputSystem.DisableDevice`.

En cada frame se lee el valor de cada sensor y se escribe en un texto del Canvas. Si el móvil no tiene un sensor, aparece como "No disponible". El botón **Sensores ON/OFF** muestra u oculta el panel.

La brújula y el GPS se arrancan en `ControlSensores` con `Input.compass.enabled = true` e `Input.location.Start()`.

### Medidas

> **Nota:** por diversos motivos no se pudo probar en la ESIT ni en sus inmediaciones, así que las pruebas se hicieron en otras coordenadas cercanas a La Laguna.

| Sensor | Valor medido |
|---|---|
| Accelerometer | (-0.02, -0.99, -0.02) |
| Gyroscope | (0.01, 0.09, -0.03) |
| Gravity | (0.00, -1.00, -0.04) |
| Attitude | (344.8, 272.2, 269.6) |
| LinearAccel | (-0.02, 0.00, 0.01) |
| MagneticField (µT) | No disponible |
| Light (lux) | No disponible |
| Pressure (hPa) | No disponible |
| Proximity (cm) | No disponible |
| Humidity (%) | No disponible |
| Temperature (°C) | No disponible |
| StepCounter | 0 |
| Brújula (grados) | 289.1 |
| Latitud | 28.477380 |
| Longitud | -16.312610 |

## Ejercicio 2: Controlar el personaje

### Mirar al norte

Se lee la brújula con `Input.compass.trueHeading` y se gira el personaje en sentido contrario. Así, aunque nos giremos con el móvil, el personaje intenta seguir mirando al norte. Se suma una corrección de 90 grados porque el móvil se usa en horizontal (`LandscapeLeft`).

Para que el giro sea suave y no a saltos se usa `Quaternion.Slerp`.

### Moverse

El personaje se mueve según la inclinación del acelerómetro: cuanto más se inclina el móvil, más rápido va.

- Con el móvil de pie, mirando hacia nosotros, el personaje está quieto.
- Al inclinarlo hacia delante o hacia atrás, avanza o retrocede.
- Al inclinarlo hacia los lados, va a la izquierda o a la derecha.

Hay una **zona muerta** de 0.1: las inclinaciones muy pequeñas se ignoran para que no se mueva solo. Los valores `MoveX` y `MoveZ` se pasan al Animator, que elige la animación (quieto, correr hacia delante, hacia un lado, etc.).

### Saltar y atacar

- **Atacar:** se toca la pantalla. Si se toca el botón de los sensores, no ataca.
- **Saltar:** se agita el móvil. Se detecta cuando el eje `y` del acelerómetro cambia de golpe  (`jumpThreshold`).

Las dos animaciones se lanzan con un *Trigger*, así que se reproducen una vez y el personaje vuelve a lo que estaba haciendo.

### Zona permitida (GPS)

Se define una zona con una latitud y una longitud mínimas y máximas, que se pueden cambiar en el Inspector. Si el móvil sale de la zona, el personaje se para. Si sigue fuera más de 5 segundos (`secondsToDie`), se reproduce la animación de muerte. Al volver a la zona, se levanta.

## Resultados

### Dentro de la zona

![Personaje controlado con los sensores](Imagenes/funcionamiento.gif)

El personaje responde a los movimientos del móvil mientras el panel muestra los valores en directo. Se puede observar que:

- Al mover el móvil cambian los valores del acelerómetro, el giroscopio y la brújula.
- Los sensores que no se pueden leer, como el de luz o el de proximidad, salen como "No disponible".
- Al final se pulsa el botón y se oculta el panel.

### Fuera de la zona

![Personaje fuera de la zona permitida](Imagenes/fuera_de_rango.gif)

Como el móvil está fuera del rango permitido, no funciona: el personaje no hace caso al acelerómetro y, pasados unos segundos, muere y se queda en el suelo.
