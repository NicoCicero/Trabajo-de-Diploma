# Sistema de Cotización de Seguros (WinForms, 4 capas)

## Patrones aplicados
- **Composite (estructural):** `CoverageComponent`, `Coverage`, `CoveragePackage` permite coberturas simples y paquetes anidados.
- **Strategy (comportamiento):** estrategias de descuento por tipo de cliente.
- **Factory Method / Simple Factory (creacional):** `DiscountStrategyFactory` decide qué estrategia instanciar.
- **Singleton (creacional):** `SqlServerConnectionManager` garantiza un único gestor de conexión.
- **Facade (estructural):** `QuoteService` simplifica la orquestación para UI.

## Arquitectura 4 capas
1. **Presentación**: WinForms.
2. **Aplicación**: casos de uso/servicios, DTOs.
3. **Dominio**: entidades, reglas de negocio y patrones.
4. **Infraestructura**: persistencia SQL Server y repositorios.

## Extensibilidad (punto 5)
Para agregar un nuevo tipo de cliente:
1. Crear nueva clase de estrategia que implemente `IDiscountStrategy`.
2. Agregar nuevo valor al enum `CustomerType`.
3. Registrar la estrategia en `DiscountStrategyFactory`.

No se modifica la entidad `Quote` ni la UI para la regla base de cálculo.

## Diagrama UML (PlantUML)
```plantuml
@startuml
abstract class CoverageComponent {
  +Name : string
  +CalculatePrice() : decimal
}
class Coverage { +BasePrice : decimal }
class CoveragePackage { +Add(component) }
CoverageComponent <|-- Coverage
CoverageComponent <|-- CoveragePackage
CoveragePackage o-- CoverageComponent

interface IDiscountStrategy { +CalculateDiscount(gross): decimal }
class ParticularDiscountStrategy
class EmpresaDiscountStrategy
class FlotaDiscountStrategy
class PromocionalDiscountStrategy
IDiscountStrategy <|.. ParticularDiscountStrategy
IDiscountStrategy <|.. EmpresaDiscountStrategy
IDiscountStrategy <|.. FlotaDiscountStrategy
IDiscountStrategy <|.. PromocionalDiscountStrategy

class DiscountStrategyFactory
class Quote
class QuoteService
class QuoteRepository
class SqlServerConnectionManager

Quote --> IDiscountStrategy
QuoteService --> QuoteRepository
QuoteRepository --> SqlServerConnectionManager
@enduml
```

## DER (normalizado)
Tablas:
- `Cotizacion(Id, Cliente, Fecha, TipoCliente, ImporteBruto, DescuentoAplicado, ImporteFinal)`
- `CotizacionCobertura(Id, CotizacionId, CoberturaNombre)`

Opcional para más normalización:
- `Cobertura(Id, Nombre, PrecioBase)`
- `CotizacionCobertura` con FK a Cobertura.
