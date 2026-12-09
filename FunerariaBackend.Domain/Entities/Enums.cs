namespace FunerariaBackend.Domain.Entities;

public enum TipoDisposicion
{
    Inhumacion,
    Cremacion
}

public enum LugarVelacion
{
    CapillaFuneraria,
    Domicilio
}

public enum TipoMovimientoInventario
{
    EntradaCompra,
    SalidaVenta,
    TrasladoSalida,
    TrasladoEntrada,
    MermaDanio,
    AjusteEntrada,
    AjusteSalida,
    AjusteDirecto
}

public enum TipoDocumentoServicio
{
    CertificadoDefuncion,
    ReciboPago,
    Factura,
    NotaRemision
}