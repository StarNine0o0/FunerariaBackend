using FunerariaBackend.Domain.Entities;
using FunerariaBackend.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace FunerariaBackend.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<InventarioSucursal> InventariosSucursales => Set<InventarioSucursal>();
    public DbSet<ServicioFunerario> ServiciosFunerarios => Set<ServicioFunerario>();
    public DbSet<DetalleServicio> DetallesServicios => Set<DetalleServicio>();
    public DbSet<DocumentoServicio> DocumentosServicio => Set<DocumentoServicio>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<ServicioCargoExtra> ServiciosCargosExtras => Set<ServicioCargoExtra>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Direccion).HasMaxLength(200);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Codigo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Medidas).HasMaxLength(100);
            entity.Property(e => e.CostoCompra).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(18,2)");
            entity.HasIndex(e => e.Codigo).IsUnique();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Rol).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<InventarioSucursal>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Stock).IsRequired();
            entity.HasIndex(e => new { e.SucursalId, e.ProductoId }).IsUnique();
            entity.HasOne(e => e.Sucursal).WithMany().HasForeignKey(e => e.SucursalId);
            entity.HasOne(e => e.Producto).WithMany().HasForeignKey(e => e.ProductoId);
        });

        modelBuilder.Entity<ServicioFunerario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Folio).IsRequired().HasMaxLength(50);
            entity.Property(e => e.NombreFinado).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FamiliarResponsable).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LugarVelacion).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TotalCobrado).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostoTotal).HasColumnType("decimal(18,2)");
            entity.HasIndex(e => e.Folio).IsUnique();
            entity.HasOne(e => e.Sucursal).WithMany().HasForeignKey(e => e.SucursalId);
        });

        modelBuilder.Entity<DetalleServicio>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PrecioCobrado).HasColumnType("decimal(18,2)");
            entity.HasOne(e => e.ServicioFunerario).WithMany(s => s.Detalles).HasForeignKey(e => e.ServicioFunerarioId);
            entity.HasOne(e => e.Producto).WithMany().HasForeignKey(e => e.ProductoId);
        });

        modelBuilder.Entity<DocumentoServicio>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("DocumentosServicio");
            entity.Property(e => e.NombreArchivoOriginal).IsRequired().HasMaxLength(255).HasColumnName("NombreArchivo");
            entity.Property(e => e.TipoDoc).IsRequired().HasColumnName("TipoDoc");
            entity.Property(e => e.RutaAlmacenamiento).IsRequired().HasMaxLength(500).HasColumnName("RutaAlmacenamiento");
            entity.Property(e => e.FechaSubida).IsRequired().HasColumnName("FechaSubida");
            entity.Property(e => e.ServicioFunerarioId).HasColumnName("ServicioFunerarioId");
            entity.HasOne(e => e.ServicioFunerario).WithMany(s => s.Documentos).HasForeignKey(e => e.ServicioFunerarioId);
        });

        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable("kardexmovimientos");
            entity.Property(e => e.Cantidad).IsRequired();
            entity.Property(e => e.TipoMovimiento).IsRequired().HasConversion<string>();
            entity.Property(e => e.Referencia).HasMaxLength(100);
            entity.Property(e => e.Usuario).HasMaxLength(100);
            entity.Property(e => e.StockAnterior).IsRequired();
            entity.Property(e => e.StockNuevo).IsRequired();
            entity.Property(e => e.Fecha).IsRequired();
            entity.HasOne(e => e.Sucursal).WithMany().HasForeignKey(e => e.SucursalId);
            entity.HasOne(e => e.Producto).WithMany().HasForeignKey(e => e.ProductoId);
        });

        modelBuilder.Entity<ServicioCargoExtra>(entity =>
        {
            entity.ToTable("servicios_cargos_extras");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Concepto).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Monto).HasPrecision(18, 2).IsRequired();
            entity.Property(e => e.FechaRegistro).IsRequired();
            entity.HasIndex(e => e.ServicioFunerarioId);
            entity.HasOne(e => e.ServicioFunerario)
                  .WithMany(s => s.CargosExtras)
                  .HasForeignKey(e => e.ServicioFunerarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Sucursal>().HasData(
            new Sucursal(1, "Guerrero", "Sucursal Guerrero"),
            new Sucursal(2, "Cuauhtémoc", "Sucursal Cuauhtémoc")
        );

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario(
                1,
                "Admin",
                "admin@funeraria.com",
                "$2a$11$Zxz2ZzRLZkINFHgYBVbRAehXiy21Jlt5VuplMMqehYoFQbohBQpeu",
                "Administrador"
            )
        );
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<Money>()
            .HaveConversion<MoneyConverter>()
            .HavePrecision(18, 2);

        configurationBuilder
            .Properties<FilePath>()
            .HaveConversion<FilePathConverter>()
            .HaveMaxLength(500);

        configurationBuilder
            .Properties<Stock>()
            .HaveConversion<StockConverter>();

        configurationBuilder
            .Properties<Folio>()
            .HaveConversion<FolioConverter>()
            .HaveMaxLength(50);
    }
}