CREATE TABLE Cotizacion (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Cliente NVARCHAR(150) NOT NULL,
    Fecha DATETIME2 NOT NULL,
    TipoCliente NVARCHAR(50) NOT NULL,
    ImporteBruto DECIMAL(18,2) NOT NULL,
    DescuentoAplicado DECIMAL(18,2) NOT NULL,
    ImporteFinal DECIMAL(18,2) NOT NULL
);

CREATE TABLE CotizacionCobertura (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CotizacionId INT NOT NULL,
    CoberturaNombre NVARCHAR(120) NOT NULL,
    CONSTRAINT FK_CotizacionCobertura_Cotizacion FOREIGN KEY (CotizacionId)
      REFERENCES Cotizacion(Id)
);
