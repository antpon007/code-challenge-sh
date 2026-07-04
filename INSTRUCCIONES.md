# Sherpa — Prueba Técnica de Ingeniería

**Tiempo estimado:** 1,5 – 2 horas  
**Lenguaje:** C# / .NET 8  
**Nivel:** 1 – 3 años de experiencia

---

## Contexto

Sherpa es una plataforma de crowdshipping peer-to-peer acelerada por Lanzadera. Conecta a personas que necesitan enviar paquetes con viajeros que ya hacen esa ruta y tienen espacio disponible. El modelo es similar a BlaBlaCar, pero para paquetes, bicicletas y mascotas.

Esta prueba tiene **tres partes**. Léelas todas antes de empezar.

---

## Estructura del repositorio

```
SherpaChallenge/
  TTLCache.cs                  ← Parte 1: implementa esto
  ShipmentStateMachine.cs      ← Parte 1: implementa esto
  ShipmentProcessor.cs         ← Parte 2: revisa esto

SherpaChallenge.Tests/
  TTLCacheTests.cs             ← NO modificar
  ShipmentStateMachineTests.cs ← NO modificar
```

---

## Parte 1 — Implementación (20 tests)

### Cómo empezar

Verás **20 tests fallando**. Tu objetivo es hacer que todos pasen **editando únicamente `TTLCache.cs` y `ShipmentStateMachine.cs`**. No modifiques los tests.

---

### 1A — TTLCache

Implementa una caché en memoria con expiración por tiempo (TTL).

**No cambies la API del cache:**

```csharp
public class TTLCache<TKey, TValue> where TKey : notnull
{
    public TTLCache(TimeSpan defaultTtl, TimeProvider? timeProvider = null)

    void Set(TKey key, TValue value, TimeSpan? ttl = null)
    bool TryGet(TKey key, out TValue value)
    bool Remove(TKey key)
    void CleanUp()
    int Count { get; }
}
```

**Comportamiento esperado:**

| Método | Qué hace |
|---|---|
| `Set` | Guarda la entrada con expiración absoluta = ahora + ttl. Si `ttl` es null, usa `defaultTtl`. Sobreescribir una clave **reinicia** su TTL. |
| `TryGet` | Devuelve `true` y el valor si existe y **no ha expirado**. Devuelve `false` si no existe o ha expirado. No elimina entradas expiradas al leer. |
| `Remove` | Elimina la clave independientemente de si ha expirado. Devuelve `true` si existía, `false` si no. |
| `CleanUp` | Elimina todas las entradas cuya expiración ya ha pasado. No toca las entradas vivas. |
| `Count` | Devuelve el número de entradas **no expiradas** en el momento de la llamada. |

**Requisitos adicionales:**
- Debe ser **thread-safe**.
- La fuente de tiempo debe ser abstracta (fíjate en cómo los tests instancian la caché).

---

### 1B — ShipmentStateMachine

Implementa una máquina de estados para el ciclo de vida de un envío en Sherpa.

**No cambies la API:**

```csharp
public enum ShipmentState
{
    Pending, Matched, PaymentHeld, InTransit, Delivered, Disputed, Cancelled
}

public class ShipmentStateMachine
{
    public ShipmentStateMachine()
    public ShipmentState Current { get; }
    public bool TryTransition(ShipmentState to)
}
```

**Mapa de transiciones válidas:**

```
Pending     → Matched, Cancelled
Matched     → PaymentHeld, Cancelled
PaymentHeld → InTransit
InTransit   → Delivered, Disputed
Delivered   → (estado terminal)
Disputed    → (estado terminal)
Cancelled   → (estado terminal)
```

**Comportamiento de `TryTransition`:**
- Si la transición es válida: cambia el estado y devuelve `true`.
- Si la transición **no** es válida: **no cambia el estado** y devuelve `false`.
- Debe ser **thread-safe**: si dos hilos intentan transicionar al mismo tiempo, exactamente uno debe ganar.

**`ValidTransitions`:** devuelve la lista de estados válidos desde el estado actual. Lista vacía para estados terminales.

---

## Parte 2 — Revisión de código

Abre `ShipmentProcessor.cs`. El código funciona, pero está **escrito deliberadamente mal**. Hay al menos **8 problemas distintos** de diseño, naming, buenas prácticas y arquitectura.

### Tu tarea

1. **Lista de todos los problemas que encuentres.** Para cada uno:
   - Descripción clara del problema
   - Por qué es un problema
   - Cómo lo arreglarías (o arréglalo directamente en el código si prefieres)

2. **Ranking de los 3 problemas más graves** por orden de impacto.

No hay un número máximo — si encuentras más de 8, mejor. Puedes añadir comentarios directamente sobre el código.

---

## Parte 3 — Diseño de sistema

*No se requiere código. Una respuesta escrita (texto, bullets o diagrama) es suficiente.*

### Escenario

Sherpa está creciendo. Debido al alto número de requests a la API estamos teniendo problemas de concurrencia. Uno de los problemas
más comunes es cuando el usuario sin querer hace click dos veces en un botón para pagar.

Diseña el sistema (frontend + backend) que pueda soportar esto. Cuanto más detallada la respuesta mejor.

No hay respuestas incorrectas — queremos ver cómo razonas sobre los trade-offs.

---

## Entrega

Sube el código a un repositorio de GitHub (público o privado, añádenos como colaboradores) o envía un zip con toda la solución.

El repositorio debe incluir:
- El código con los tests pasando
- Comentatios con la revisión de código
- Respuesta con el diseño de sistema

**No subas** ficheros de build (`bin/`, `obj/`).

---

## Criterios de evaluación

| Área | Qué miramos |
|---|---|
| Implementación | Tests pasando, correctitud, edge cases |
| Calidad de código | Naming, estructura, manejo de errores, thread safety |
| Revisión | Profundidad del análisis, priorización, soluciones propuestas |
| Diseño | Claridad del razonamiento, consciencia de trade-offs, pragmatismo |

Buena suerte 🚀
