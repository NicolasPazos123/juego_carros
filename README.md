# Juego de carros (Prototype 1)

Materia: Lenguajes de Programación | Periodo: 2026-2 | Estado: Completado

## Capturas / Demo

![Diagrama del prototipo](docs/screenshots/main.svg)

> Diagrama del prototipo (escena `Assets/Scenes/Prototype 1.unity`)

## Funcionalidad

- [x] Escena de la carretera, vehículo y movimiento con el teclado. [Commit](https://github.com/NicolasPazos123/juego_carros/commit/41304ca38bb9b6546c84ff4faa69c4f3e81e9695)
- [x] Materiales y ajustes de render (URP). [Commit](https://github.com/NicolasPazos123/juego_carros/commit/2ee2358e8df62b73890d6f4d2fe8f3804a9d04c3)
- [x] Cámara que sigue al carro y límites para que no salga de la carretera. [Commit](https://github.com/NicolasPazos123/juego_carros/commit/86ad4c7519d67f90fede0559d32585c002630e4b)

## Tecnologías

`C#` | `Unity 6.3 LTS` | `URP` | `Git`

## Ejecución

```bash
git clone https://github.com/NicolasPazos123/juego_carros.git
cd juego_carros
# Abrir la carpeta con Unity Hub (Unity 6000.3.29f1)
# Abrir "Assets/Scenes/Prototype 1.unity" y presionar Play (W/S avanza, A/D gira)
```

## Métricas de Progreso

| Indicador | Valor |
|---|---|
| Commits totales | 6 |
| Issues/PRs fusionados | 0/0 |
| Cobertura de pruebas | No medida (sin pruebas automatizadas) |
| Última actualización | 2026-12-17 |

## Reflexión y Aprendizajes

- **Habilidades desarrolladas:** mover objetos en 3D con `Translate` y `Rotate` multiplicando por `Time.deltaTime`, y posicionar la cámara en `LateUpdate`.
- **Qué funcionó bien:** limitar la posición con `Mathf.Clamp` resolvió de forma simple que el carro se saliera de la carretera.
- **Qué se podría mejorar:** agregar obstáculos, un contador de tiempo y física con Rigidbody en lugar de mover el Transform directamente.
- **Conceptos clave aplicados de la materia:** scripts como componentes, variables públicas editables desde el Inspector y el bucle de juego.
