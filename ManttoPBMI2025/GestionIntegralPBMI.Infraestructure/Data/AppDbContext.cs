using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionIntegralPBMI.Core.Entities;
using System.Reflection.Emit;


namespace GestionIntegralPBMI.Infraestructure.Data
{




    public class AppDbContext : IdentityDbContext<CustomUser, IdentityRole, string>

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public virtual DbSet<ACTIVIDADES_DETALLE> ACTIVIDADES_DETALLEs { get; set; }

        public virtual DbSet<ACTIVIDADES_INSTALACIONE> ACTIVIDADES_INSTALACIONEs { get; set; }

        public virtual DbSet<ACTIVIDADES_MANTTO> ACTIVIDADES_MANTTOs { get; set; }

        public virtual DbSet<ACTIVIDADES_PBMI> ACTIVIDADES_PBMIs { get; set; }

        public virtual DbSet<ACTIVIDADES_PBMI_DETALLE> ACTIVIDADES_PBMI_DETALLEs { get; set; }

        public virtual DbSet<Actividad> Actividads { get; set; }

        public virtual DbSet<ActividadAplicacion> ActividadAplicacions { get; set; }

        public virtual DbSet<ActividadFrecuencium> ActividadFrecuencia { get; set; }

        //public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

        //public virtual DbSet<AspNetRoleClaim> AspNetRoleClaims { get; set; }

        //public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

        //public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

        //public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

        //public virtual DbSet<AspNetUserRole> AspNetUserRoles { get; set; }

        //public virtual DbSet<AspNetUserToken> AspNetUserTokens { get; set; }

        public virtual DbSet<Autorizacion> Autorizacions { get; set; }

        public virtual DbSet<CAT_ACTIVIDADES_PRINCIPALE> CAT_ACTIVIDADES_PRINCIPALEs { get; set; }

        public virtual DbSet<CAT_ACTIVIDAD_GAE> CAT_ACTIVIDAD_GAEs { get; set; }

        public virtual DbSet<CAT_ACTIVO_PRODUCCION> CAT_ACTIVO_PRODUCCIONs { get; set; }

        public virtual DbSet<CAT_CLASIFICACIONES_ACTIVIDADE> CAT_CLASIFICACIONES_ACTIVIDADEs { get; set; }

        public virtual DbSet<CAT_COMPANIum> CAT_COMPANIAs { get; set; }

        public virtual DbSet<CAT_CONTRATO> CAT_CONTRATOs { get; set; }

        public virtual DbSet<CAT_ENTIDAD_FEDERATIVA> CAT_ENTIDAD_FEDERATIVAs { get; set; }

        public virtual DbSet<CAT_ESPECIALIDAD> CAT_ESPECIALIDADs { get; set; }

        public virtual DbSet<CAT_ESPECIALIDAD_MANTENIMIENTO> CAT_ESPECIALIDAD_MANTENIMIENTOs { get; set; }

        public virtual DbSet<CAT_ESTATUS_CONTRATO> CAT_ESTATUS_CONTRATOs { get; set; }

        public virtual DbSet<CAT_FASE_OBRA> CAT_FASE_OBRAs { get; set; }

        public virtual DbSet<CAT_FECHAS_POT> CAT_FECHAS_POTs { get; set; }

        public virtual DbSet<CAT_FORMATO_PBI> CAT_FORMATO_PBIs { get; set; }

        public virtual DbSet<CAT_FRECUENCIum> CAT_FRECUENCIAs { get; set; }

        public virtual DbSet<CAT_GERENCIum> CAT_GERENCIAs { get; set; }

        public virtual DbSet<CAT_GRUPOS_INSTALACIONES_EQUIPO> CAT_GRUPOS_INSTALACIONES_EQUIPOs { get; set; }

        public virtual DbSet<CAT_INSTALACIONE> CAT_INSTALACIONEs { get; set; }

        public virtual DbSet<CAT_INSTALACION_K> CAT_INSTALACION_Ks { get; set; }

        public virtual DbSet<CAT_INTERVENCION_POZO> CAT_INTERVENCION_POZOs { get; set; }

        public virtual DbSet<CAT_MATRIZ_GENERAL> CAT_MATRIZ_GENERALs { get; set; }

        public virtual DbSet<CAT_MUNICIPIO> CAT_MUNICIPIOs { get; set; }

        public virtual DbSet<CAT_PLANES_SAP> CAT_PLANES_SAPs { get; set; }

        public virtual DbSet<CAT_PROGRAMA> CAT_PROGRAMAs { get; set; }

        public virtual DbSet<CAT_PROGRAMAFINANCIERO> CAT_PROGRAMAFINANCIEROs { get; set; }

        public virtual DbSet<CAT_RESIDENCIA_ADMINISTRATIVA> CAT_RESIDENCIA_ADMINISTRATIVAs { get; set; }

        public virtual DbSet<CAT_RESPONSABLE_ACTIVIDAD> CAT_RESPONSABLE_ACTIVIDADs { get; set; }

        public virtual DbSet<CAT_RESPONSABLE_CONTRATO> CAT_RESPONSABLE_CONTRATOs { get; set; }

        public virtual DbSet<CAT_SUBACTIVIDADE> CAT_SUBACTIVIDADEs { get; set; }

        public virtual DbSet<CAT_SUBCLASIFICACIONES_ACTIVIDADE> CAT_SUBCLASIFICACIONES_ACTIVIDADEs { get; set; }

        public virtual DbSet<CAT_SUBDIRECCION> CAT_SUBDIRECCIONs { get; set; }

        public virtual DbSet<CAT_TIPOS_ANOMALIAS> CAT_TIPOS_ANOMALIASes { get; set; }

        public virtual DbSet<CAT_TIPOS_EQUIPO> CAT_TIPOS_EQUIPOs { get; set; }

        public virtual DbSet<CAT_TIPOS_MANTENIMIENTO> CAT_TIPOS_MANTENIMIENTOs { get; set; }

        public virtual DbSet<CAT_TIPOS_OBJETO> CAT_TIPOS_OBJETOs { get; set; }

        public virtual DbSet<CAT_TIPO_OBRA> CAT_TIPO_OBRAs { get; set; }

        public virtual DbSet<CAT_TipoActividad> CAT_TipoActividads { get; set; }

        public virtual DbSet<CAT_TipoCalculo> CAT_TipoCalculos { get; set; }

        public virtual DbSet<CAT_TipoCargaArchivo> CAT_TipoCargaArchivos { get; set; }

        public virtual DbSet<CAT_TipoPrograma> CAT_TipoProgramas { get; set; }

        public virtual DbSet<CatCategorium> CatCategoria { get; set; }

        public virtual DbSet<CatClaseActividad> CatClaseActividads { get; set; }

        public virtual DbSet<CatTipoActivoMantenimiento> CatTipoActivoMantenimientos { get; set; }

        public virtual DbSet<CatUnidadMedidaActividad> CatUnidadMedidaActividads { get; set; }

        public virtual DbSet<EQUIPO> EQUIPOs { get; set; }

        public virtual DbSet<Menu> Menus { get; set; }

        public virtual DbSet<MenuRol> MenuRols { get; set; }

        public virtual DbSet<MontoPresupuestalActivo> MontoPresupuestalActivos { get; set; }

        public virtual DbSet<NivelesEquipo> NivelesEquipos { get; set; }

        public virtual DbSet<Permiso> Permisos { get; set; }

        public virtual DbSet<Persona> Personas { get; set; }

        public virtual DbSet<Rol> Rols { get; set; }

        public virtual DbSet<RolPermiso> RolPermisos { get; set; }

        public virtual DbSet<RolUsuario> RolUsuarios { get; set; }

        public virtual DbSet<STG_EQUIPO> STG_EQUIPOs { get; set; }

        public virtual DbSet<Usuario> Usuarios { get; set; }

        public virtual DbSet<Usuario_Permiso_Sector> Usuario_Permiso_Sectors { get; set; }

        public virtual DbSet<Usuarios_Nivel> Usuarios_Nivels { get; set; }

        public virtual DbSet<VW_CONTRATOS_COMPLETO> VW_CONTRATOS_COMPLETOs { get; set; }

        public virtual DbSet<V_FORMATO_PBI_COMPLETO> V_FORMATO_PBI_COMPLETOs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

            modelBuilder.Entity<ACTIVIDADES_DETALLE>(entity =>
            {
                entity.HasKey(e => e.ID_ACTIVIDADDETALLE).HasName("PK__ACTIVIDA__CFDBD5FA1CF05ECB");

                entity.ToTable("ACTIVIDADES_DETALLES");

                entity.Property(e => e.ABR_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.ABR_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.AGO_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.AGO_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.ANIO)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.ANIO_CALCULADO)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.BLOQUEADO).HasDefaultValue(false);
                entity.Property(e => e.DIC_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.DIC_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.ENE_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.ENE_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.FEB_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.FEB_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.FECHA_CALCULO).HasColumnType("datetime");
                entity.Property(e => e.JUL_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.JUL_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.JUN_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.JUN_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.MAR_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.MAR_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.MAY_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.MAY_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.NOV_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.NOV_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.OCT_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.OCT_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.PERIODO_CALCULADO).HasMaxLength(10);
                entity.Property(e => e.PRECIO_CONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.PRECIO_UNIT_ADM).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.PRECIO_UNIT_TER).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.SEP_PESOS).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.SEP_PESOSCONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.UNIDADES)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.IdActividadesMaestroNavigation).WithMany(p => p.ACTIVIDADES_DETALLEs)
                    .HasForeignKey(d => d.IdActividadesMaestro)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ACTIVIDADES_DETALLES_ACTIVIDADES_MANTTO");
            });

            modelBuilder.Entity<ACTIVIDADES_INSTALACIONE>(entity =>
            {
                entity.HasKey(e => e.ID_ACTIVIDAD_INSTALACION);

                entity.ToTable("ACTIVIDADES_INSTALACIONES");

                entity.Property(e => e.AREA_EJECUTORA).IsUnicode(false);
                entity.Property(e => e.CLASE_ACTIVIDAD).IsUnicode(false);
                entity.Property(e => e.CLAVE_EQUIPO).IsUnicode(false);
                entity.Property(e => e.CLAVE_SAP)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.DENOMINACION_ACTIVIDAD).IsUnicode(false);
                entity.Property(e => e.DENOMINACION_ACTIVO_PRODUCCION).IsUnicode(false);
                entity.Property(e => e.DENOMINACION_EQUIPO).IsUnicode(false);
                entity.Property(e => e.DENOMINACION_FRECUENCIA)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.DENOMINACION_INSTALACION).IsUnicode(false);
                entity.Property(e => e.DENOMINACION_SUBDIRECCION).IsUnicode(false);
                entity.Property(e => e.DENOMINACION_UNIDADES).IsUnicode(false);
                entity.Property(e => e.DESCRIPCION_ACTIVIDAD).IsUnicode(false);
                entity.Property(e => e.DESCRIPCION_PRECIO).IsUnicode(false);
                entity.Property(e => e.NOMENCLATURA).IsUnicode(false);
                entity.Property(e => e.PRECIO_ADMIN).HasColumnType("money");
                entity.Property(e => e.PRECIO_PRIV).HasColumnType("money");
                entity.Property(e => e.PROGRAMA_PRESUPUESTAL).IsUnicode(false);
                entity.Property(e => e.TIPO_EQUIPO).IsUnicode(false);
                entity.Property(e => e.TIPO_MANTENIMIENTO).IsUnicode(false);
                entity.Property(e => e.UT_INSTALACION).IsUnicode(false);
            });

            modelBuilder.Entity<ACTIVIDADES_MANTTO>(entity =>
            {
                entity.HasKey(e => e.ID_ACTIVIDAD).HasName("PK__ACTIVIDA__CFDBD5FA1E5414CF");

                entity.ToTable("ACTIVIDADES_MANTTO");

                entity.Property(e => e.ANIO)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionComponente)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FRECUENCIA)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSAP)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.PRECIO_CONTRATO).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.PRECIO_UNIT_ADM).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.PRECIO_UNIT_TER).HasColumnType("numeric(30, 2)");
                entity.Property(e => e.UNIDADES)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ACTIVIDADES_PBMI>(entity =>
            {
                entity.HasKey(e => e.idActividadPBMI).HasName("PK_Actividade");

                entity.ToTable("ACTIVIDADES_PBMI");

                entity.Property(e => e.DescripcionActivo).IsUnicode(false);
                entity.Property(e => e.DescripcionResponsableContrato).IsUnicode(false);
                entity.Property(e => e.DescripcionResponsableContratoAdecuado).IsUnicode(false);
                entity.Property(e => e.actividadMeta).IsUnicode(false);
                entity.Property(e => e.claveActivo).IsUnicode(false);
                entity.Property(e => e.clavePrograma).IsUnicode(false);
                entity.Property(e => e.claveUnidad).IsUnicode(false);
                entity.Property(e => e.colorCriticicad).IsUnicode(false);
                entity.Property(e => e.condicionOperativa).IsUnicode(false);
                entity.Property(e => e.descripcionActividadGAE).IsUnicode(false);
                entity.Property(e => e.descripcionActividadPrincipal).IsUnicode(false);
                entity.Property(e => e.descripcionAmpliada).IsUnicode(false);
                entity.Property(e => e.descripcionClasificacionActividad).IsUnicode(false);
                entity.Property(e => e.descripcionEquipo).IsUnicode(false);
                entity.Property(e => e.descripcionEquipoInferior).IsUnicode(false);
                entity.Property(e => e.descripcionEspecialidad).IsUnicode(false);
                entity.Property(e => e.descripcionFaseObra).IsUnicode(false);
                entity.Property(e => e.descripcionGrupoInstalacion).IsUnicode(false);
                entity.Property(e => e.descripcionInstalacionK).IsUnicode(false);
                entity.Property(e => e.descripcionInstalacionSAP).IsUnicode(false);
                entity.Property(e => e.descripcionPot).IsUnicode(false);
                entity.Property(e => e.descripcionResponsableActividad).IsUnicode(false);
                entity.Property(e => e.descripcionSubActividad).IsUnicode(false);
                entity.Property(e => e.descripcionSubclasificacionActividad).IsUnicode(false);
                entity.Property(e => e.descripcionTipoAnomaria).IsUnicode(false);
                entity.Property(e => e.descripcionTipoEquipo).IsUnicode(false);
                entity.Property(e => e.descripcionTipoMantenimiento).IsUnicode(false);
                entity.Property(e => e.descripcionUnidad).IsUnicode(false);
                entity.Property(e => e.estatusContrato).IsUnicode(false);
                entity.Property(e => e.estatusContratoAdecuado).IsUnicode(false);
                entity.Property(e => e.frecuenciaDescGAM).IsUnicode(false);
                entity.Property(e => e.idActividadGAE).IsUnicode(false);
                entity.Property(e => e.idInstalacionUT).IsUnicode(false);
                entity.Property(e => e.intervencionPozo).IsUnicode(false);
                entity.Property(e => e.masterKey).IsUnicode(false);
                entity.Property(e => e.nomenclaturaCSU).IsUnicode(false);
                entity.Property(e => e.numeroContrato).IsUnicode(false);
                entity.Property(e => e.numeroContratoAdecuado).IsUnicode(false);
                entity.Property(e => e.numeroIniciativa).IsUnicode(false);
                entity.Property(e => e.numeroIniciativaAdecuado).IsUnicode(false);
                entity.Property(e => e.numeroSAPEquipo).IsUnicode(false);
                entity.Property(e => e.numeroSAPinferior).IsUnicode(false);
                entity.Property(e => e.planSAP).IsUnicode(false);
                entity.Property(e => e.programaPresupuestario).IsUnicode(false);
                entity.Property(e => e.supervisorActividad).IsUnicode(false);
                entity.Property(e => e.tagEquipo).IsUnicode(false);
                entity.Property(e => e.tipoFrecuencia).IsUnicode(false);
                entity.Property(e => e.tipoObra).IsUnicode(false);
            });

            modelBuilder.Entity<ACTIVIDADES_PBMI_DETALLE>(entity =>
            {
                entity.HasKey(e => e.idDetalle).HasName("PK_PBMI_DETALLES");

                entity.ToTable("ACTIVIDADES_PBMI_DETALLES");

                entity.Property(e => e.FIS_ABR_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_ABR_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_AGO_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_AGO_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_DIC_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_DIC_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_ENE_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_ENE_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_FEB_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_FEB_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_JUL_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_JUL_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_JUN_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_JUN_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_MAR_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_MAR_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_MAY_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_MAY_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_NOV_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_NOV_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_OCT_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_OCT_REAL).IsUnicode(false);
                entity.Property(e => e.FIS_SEP_PROG).IsUnicode(false);
                entity.Property(e => e.FIS_SEP_REAL).IsUnicode(false);
                entity.Property(e => e.frecuenciaDescGAM).IsUnicode(false);
                entity.Property(e => e.tipoFrecuencia).IsUnicode(false);
            });

            modelBuilder.Entity<Actividad>(entity =>
            {
                entity.HasKey(e => e.ActividadID).HasName("PK__Activida__981483F05CA0970C");

                entity.ToTable("Actividad");

                entity.HasIndex(e => new { e.CategoriaID, e.IdTipoEquipo, e.IdTipoMantenimiento, e.ClaseActividadID }, "IX_Actividad_Lookup");

                entity.HasIndex(e => new { e.CategoriaID, e.IdTipoEquipo, e.IdTipoMantenimiento, e.ClaseActividadID, e.Descripcion, e.UnidadMedidaActividadID }, "UQ_Actividad").IsUnique();

                entity.Property(e => e.Descripcion).HasMaxLength(500);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Categoria).WithMany(p => p.Actividads)
                    .HasForeignKey(d => d.CategoriaID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Actividad_Categoria");

                entity.HasOne(d => d.ClaseActividad).WithMany(p => p.Actividads)
                    .HasForeignKey(d => d.ClaseActividadID)
                    .HasConstraintName("FK_Actividad_ClaseActividad");

                entity.HasOne(d => d.IdTipoEquipoNavigation).WithMany(p => p.Actividads)
                    .HasForeignKey(d => d.IdTipoEquipo)
                    .HasConstraintName("FK_Actividad_TipoEquipo");

                entity.HasOne(d => d.IdTipoMantenimientoNavigation).WithMany(p => p.Actividads)
                    .HasForeignKey(d => d.IdTipoMantenimiento)
                    .HasConstraintName("FK_Actividad_TipoMantenimiento");

                entity.HasOne(d => d.UnidadMedidaActividad).WithMany(p => p.Actividads)
                    .HasForeignKey(d => d.UnidadMedidaActividadID)
                    .HasConstraintName("FK_Actividad_UnidadMedidaActividad");
            });

            modelBuilder.Entity<ActividadAplicacion>(entity =>
            {
                entity.HasKey(e => new { e.ActividadFrecuenciaID, e.TipoActivoID });

                entity.ToTable("ActividadAplicacion");

                entity.HasIndex(e => new { e.TipoActivoID, e.Aplica }, "IX_ActividadAplicacion_TipoActivo");

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.ActividadFrecuencia).WithMany(p => p.ActividadAplicacions)
                    .HasForeignKey(d => d.ActividadFrecuenciaID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Aplicacion_ActividadFrecuencia");

                entity.HasOne(d => d.TipoActivo).WithMany(p => p.ActividadAplicacions)
                    .HasForeignKey(d => d.TipoActivoID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Aplicacion_TipoActivo");
            });

            modelBuilder.Entity<ActividadFrecuencium>(entity =>
            {
                entity.HasKey(e => e.ActividadFrecuenciaID).HasName("PK__Activida__9180E427F38157E5");

                entity.HasIndex(e => e.ActividadID, "IX_ActividadFrecuencia_Actividad");

                entity.HasIndex(e => e.IdFrecuencia, "IX_ActividadFrecuencia_Frecuencia");

                entity.HasIndex(e => new { e.ActividadID, e.IdFrecuencia }, "UQ_ActividadFrecuencia").IsUnique();

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Actividad).WithMany(p => p.ActividadFrecuencia)
                    .HasForeignKey(d => d.ActividadID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ActividadFrecuencia_Actividad");

                entity.HasOne(d => d.IdFrecuenciaNavigation).WithMany(p => p.ActividadFrecuencia)
                    .HasForeignKey(d => d.IdFrecuencia)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ActividadFrecuencia_Frecuencia");
            });

            modelBuilder.Entity<AspNetRole>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Id).HasMaxLength(450);
                entity.Property(e => e.Name).HasMaxLength(256);
                entity.Property(e => e.NormalizedName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetRoleClaim>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.RoleId).HasMaxLength(450);
            });

            modelBuilder.Entity<AspNetUser>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__AspNetUs__3214EC070BB0648A");

                entity.Property(e => e.Email).HasMaxLength(256);
                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);
                entity.Property(e => e.NormalizedUserName).HasMaxLength(256);
                entity.Property(e => e.PhoneNumber).HasMaxLength(15);
                entity.Property(e => e.UserName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetUserClaim>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.UserId).HasMaxLength(450);
            });

            modelBuilder.Entity<AspNetUserLogin>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.LoginProvider).HasMaxLength(450);
                entity.Property(e => e.ProviderDisplayName).HasMaxLength(256);
                entity.Property(e => e.ProviderKey).HasMaxLength(450);
                entity.Property(e => e.UserId).HasMaxLength(450);
            });

            modelBuilder.Entity<AspNetUserRole>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.RoleId).HasMaxLength(450);
                entity.Property(e => e.UserId).HasMaxLength(450);
            });

            modelBuilder.Entity<AspNetUserToken>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.LoginProvider).HasMaxLength(450);
                entity.Property(e => e.Name).HasMaxLength(450);
                entity.Property(e => e.UserId).HasMaxLength(450);
            });

            modelBuilder.Entity<Autorizacion>(entity =>
            {
                entity.HasKey(e => e.IdAutorizacion);

                entity.ToTable("Autorizacion");

                entity.Property(e => e.Anio)
                    .HasMaxLength(4)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_ACTIVIDADES_PRINCIPALE>(entity =>
            {
                entity.HasKey(e => e.IdActividadPrincipal).HasName("PK__CAT_ACTI__6A6E2336CCB71E58");

                entity.ToTable("CAT_ACTIVIDADES_PRINCIPALES");

                entity.Property(e => e.DescripcionActividadPrincipal)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_ACTIVIDAD_GAE>(entity =>
            {
                entity.HasKey(e => e.IdActividadGAE).HasName("PK__CAT_ACTI__63FCE6011E012BDB");

                entity.ToTable("CAT_ACTIVIDAD_GAE");

                entity.Property(e => e.DescripcionActividadGAE)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_ACTIVO_PRODUCCION>(entity =>
            {
                entity.HasKey(e => e.IdActivoProduccion).HasName("PK__CAT_ACTI__EF77EC5C3AEF2519");

                entity.ToTable("CAT_ACTIVO_PRODUCCION");

                entity.Property(e => e.Clave)
                    .HasMaxLength(10)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionActivo)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Subdireccion).WithMany(p => p.CAT_ACTIVO_PRODUCCIONs)
                    .HasForeignKey(d => d.SubdireccionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CAT_ACTIVO_PRODUCCION_CAT_ACTIVO_PRODUCCION");
            });

            modelBuilder.Entity<CAT_CLASIFICACIONES_ACTIVIDADE>(entity =>
            {
                entity.HasKey(e => e.idClasificacionActividad).HasName("PK_Clasificaciones_Actividades");

                entity.ToTable("CAT_CLASIFICACIONES_ACTIVIDADES");

                entity.Property(e => e.descripcionClasificacionActividad).IsUnicode(false);
            });

            modelBuilder.Entity<CAT_COMPANIum>(entity =>
            {
                entity.HasKey(e => e.IdCompania).HasName("PK__CAT_COMP__12C8F03357F6EF03");

                entity.ToTable("CAT_COMPANIA");

                entity.Property(e => e.Compania)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_CONTRATO>(entity =>
            {
                entity.HasKey(e => e.IdContrato).HasName("PK__CAT_CONT__8569F05ABECC9B5F");

                entity.ToTable("CAT_CONTRATOS");

                entity.Property(e => e.Comentarios)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionContrato)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.DisponibleMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.DisponiblePorcentaje).HasColumnType("decimal(5, 2)");
                entity.Property(e => e.DisponibleUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.MontoEjercidoMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoEjercidoUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoActualMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoActualUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoContratadoMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoContratadoUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMinimoContratadoMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMinimoContratadoUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.NumeroContrato)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroIniciativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSAPConsulta)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasDefaultValueSql("(suser_sname())");
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.IdCompaniaNavigation).WithMany(p => p.CAT_CONTRATOs)
                    .HasForeignKey(d => d.IdCompania)
                    .HasConstraintName("FK_CAT_CONTRATOS_COMPANIA");

                entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.CAT_CONTRATOs)
                    .HasForeignKey(d => d.IdEspecialidad)
                    .HasConstraintName("FK_CAT_CONTRATOS_ESPECIALIDAD");

                entity.HasOne(d => d.IdEstatusContratoNavigation).WithMany(p => p.CAT_CONTRATOs)
                    .HasForeignKey(d => d.IdEstatusContrato)
                    .HasConstraintName("FK_CAT_CONTRATOS_ESTATUS");

                entity.HasOne(d => d.IdGerenciaNavigation).WithMany(p => p.CAT_CONTRATOs)
                    .HasForeignKey(d => d.IdGerencia)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CAT_CONTRATOS_GERENCIA");

                entity.HasOne(d => d.IdResidenciaAdministrativaNavigation).WithMany(p => p.CAT_CONTRATOs)
                    .HasForeignKey(d => d.IdResidenciaAdministrativa)
                    .HasConstraintName("FK_CAT_CONTRATOS_RESIDENCIA");
            });

            modelBuilder.Entity<CAT_ENTIDAD_FEDERATIVA>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("CAT_ENTIDAD_FEDERATIVA");

                entity.Property(e => e.AbreviaturaISO)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IdEntidad).ValueGeneratedOnAdd();
                entity.Property(e => e.NombreCapital)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NombreEntidad)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_ESPECIALIDAD>(entity =>
            {
                entity.HasKey(e => e.IdEspecialidad).HasName("PK__CAT_ESPE__693FA0AFEEFE6F8A");

                entity.ToTable("CAT_ESPECIALIDAD");

                entity.Property(e => e.Especialidad)
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_ESPECIALIDAD_MANTENIMIENTO>(entity =>
            {
                entity.HasKey(e => e.IdEspecialidad).HasName("PK__CAT_ESPE__693FA0AFAF5212DF");

                entity.ToTable("CAT_ESPECIALIDAD_MANTENIMIENTO");

                entity.Property(e => e.DescripcionEspecialidad)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_ESTATUS_CONTRATO>(entity =>
            {
                entity.HasKey(e => e.IdEstatusContrato).HasName("PK__CAT_ESTA__0F5F46BF1C8DEAF8");

                entity.ToTable("CAT_ESTATUS_CONTRATO");

                entity.Property(e => e.EstatusContrato)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_FASE_OBRA>(entity =>
            {
                entity.HasKey(e => e.IdFaseObra).HasName("PK__CAT_FASE__057D74A7E007CA9D");

                entity.ToTable("CAT_FASE_OBRA");

                entity.Property(e => e.DescripcionFaseObra)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_FECHAS_POT>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("CAT_FECHAS_POTS");

                entity.Property(e => e.FechaCierrePots)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasComment("Fecha considerada como ultima para el cierre del periodo correspondiente ");
                entity.Property(e => e.FechaFinalPots)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasComment("Fecha considerada como Final del perido correspondiente ");
                entity.Property(e => e.FechaInicioPots)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasComment("Fecha considerada como inicio del perido correspondiente ");
                entity.Property(e => e.ID_CAT_FECHAS_POTS).ValueGeneratedOnAdd();
                entity.Property(e => e.NumPots)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasComment("Numero de Pots Correspondiente al perido");
                entity.Property(e => e.tipo_asignacion)
                    .HasMaxLength(2)
                    .HasComment("Determina si el registro es para validar las pantalla de autorizar actividades o para registrar avances");
                entity.Property(e => e.years)
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_FORMATO_PBI>(entity =>
            {
                entity.HasKey(e => e.IdFormatoPBI).HasName("PK__CAT_FORM__836F4701036669B7");

                entity.ToTable("CAT_FORMATO_PBI");

                entity.Property(e => e.ActivoProduccion)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.CostoTotalAnual).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostoTotalTarea).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostoUnitarioActividad).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Estatus)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("Activo");
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_FRECUENCIum>(entity =>
            {
                entity.HasKey(e => e.IdFrecuencia).HasName("PK__CAT_FREC__CEAE124A2FE2C516");

                entity.ToTable("CAT_FRECUENCIA");

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Frecuencia)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.FrecuenciaDecimal).HasColumnType("decimal(18, 4)");
                entity.Property(e => e.FrecuenciaDescGAM)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.TipoFrecuencia)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .IsFixedLength();
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_GERENCIum>(entity =>
            {
                entity.HasKey(e => e.IdGerencia).HasName("PK__CAT_GERE__CE6FA49E9FA8503A");

                entity.ToTable("CAT_GERENCIA");

                entity.Property(e => e.Gerencia)
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_GRUPOS_INSTALACIONES_EQUIPO>(entity =>
            {
                entity.HasKey(e => e.idGrupoInstalacionEquipo).HasName("PK_InstalacionEquipo");

                entity.ToTable("CAT_GRUPOS_INSTALACIONES_EQUIPOS");

                entity.Property(e => e.codigoGrupoInstalacionEquipo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.descripcionGrupoInstalacionEquipo).IsUnicode(false);
            });

            modelBuilder.Entity<CAT_INSTALACIONE>(entity =>
            {
                entity.HasKey(e => e.IdInstalacion).HasName("PK__CAT_INST__03A6C039E8916B94");

                entity.ToTable("CAT_INSTALACIONES");

                entity.Property(e => e.ClaveSapDucto)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CondicionFueraOperacion)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.CondicionOperativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionInstalacionSAP)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.Destino)
                    .HasMaxLength(200)
                    .IsUnicode(false);
                entity.Property(e => e.DiametroPulg).HasColumnType("decimal(10, 2)");
                entity.Property(e => e.DuctoTipo)
                    .HasMaxLength(30)
                    .IsUnicode(false);
                entity.Property(e => e.EntidadFederativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.IdInstalacionUT)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Latitud)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Longitud)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.LongitudClase12Km).HasColumnType("decimal(18, 6)");
                entity.Property(e => e.LongitudKm).HasColumnType("decimal(18, 6)");
                entity.Property(e => e.ManttoIntegralExterno)
                    .HasMaxLength(30)
                    .IsUnicode(false);
                entity.Property(e => e.NombreCortoInstalacion)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Origen)
                    .HasMaxLength(200)
                    .IsUnicode(false);
                entity.Property(e => e.PrioridadAtencionTecEcon)
                    .HasMaxLength(120)
                    .IsUnicode(false);
                entity.Property(e => e.Proceso)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.QuienAdministra)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.RelevanciaEstrategica)
                    .HasMaxLength(120)
                    .IsUnicode(false);
                entity.Property(e => e.TipoInstalacion)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.TipoRegistro)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasDefaultValue("INSTALACION");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.IdActivoNavigation).WithMany(p => p.CAT_INSTALACIONEs)
                    .HasForeignKey(d => d.IdActivo)
                    .HasConstraintName("FK_CAT_INSTALACIONES_CAT_ACTIVO_PRODUCCION");

                entity.HasOne(d => d.ServicioNavigation).WithMany(p => p.CAT_INSTALACIONEs)
                    .HasForeignKey(d => d.Servicio)
                    .HasConstraintName("FK_CAT_INSTALACIONES_CatTipoActivoMantenimiento");
            });

            modelBuilder.Entity<CAT_INSTALACION_K>(entity =>
            {
                entity.HasKey(e => e.IdInstalacionK).HasName("PK__CAT_INST__A865B7609CAE8F38");

                entity.ToTable("CAT_INSTALACION_K");

                entity.Property(e => e.DescripcionInstalacionK)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_INTERVENCION_POZO>(entity =>
            {
                entity.HasKey(e => e.IdIntervencionPozo).HasName("PK__CAT_INTE__E6C0A3205AD2192E");

                entity.ToTable("CAT_INTERVENCION_POZO");

                entity.Property(e => e.DescripcionIntervencionPozo)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_MATRIZ_GENERAL>(entity =>
            {
                entity.HasKey(e => e.idMatrizGeneral).HasName("PK_Matriz_General");

                entity.ToTable("CAT_MATRIZ_GENERAL");

                entity.Property(e => e.claseActSAP).IsUnicode(false);
                entity.Property(e => e.claseOrdenPEF).IsUnicode(false);
                entity.Property(e => e.prog).IsUnicode(false);
                entity.Property(e => e.tipoObjeto).IsUnicode(false);

                entity.HasOne(d => d.idTipoMantenimientoNavigation).WithMany(p => p.CAT_MATRIZ_GENERALs)
                    .HasForeignKey(d => d.idTipoMantenimiento)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CAT_MATRIZ_GENERAL_TIPOS_MANTENIMIENTO");
            });

            modelBuilder.Entity<CAT_MUNICIPIO>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("CAT_MUNICIPIO");

                entity.Property(e => e.CabeceraMunicipal)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CodigoINEGI)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IdMunicipio).ValueGeneratedOnAdd();
                entity.Property(e => e.NombreMunicipio)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_PLANES_SAP>(entity =>
            {
                entity.HasKey(e => e.IdPlanSAP).HasName("PK__CAT_PLAN__41DFA21EB18C26D2");

                entity.ToTable("CAT_PLANES_SAP");

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.IdAnomalia)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IdHIM)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroPlanSAP)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_PROGRAMA>(entity =>
            {
                entity.HasKey(e => e.IdPrograma).HasName("PK__CAT_PROG__AF94ECA5137390E5");

                entity.ToTable("CAT_PROGRAMAS");

                entity.Property(e => e.ClavePrograma)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionPrograma)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_PROGRAMAFINANCIERO>(entity =>
            {
                entity.HasKey(e => e.ProgramaFinancieroId);

                entity.ToTable("CAT_PROGRAMAFINANCIERO");

                entity.Property(e => e.Nombre).HasMaxLength(50);
            });

            modelBuilder.Entity<CAT_RESIDENCIA_ADMINISTRATIVA>(entity =>
            {
                entity.HasKey(e => e.IdResidencia).HasName("PK__CAT_RESI__C80C02E15062C185");

                entity.ToTable("CAT_RESIDENCIA_ADMINISTRATIVA");

                entity.Property(e => e.ResidenciaAdministrativa)
                    .HasMaxLength(150)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_RESPONSABLE_ACTIVIDAD>(entity =>
            {
                entity.HasKey(e => e.IdResponsableActividad).HasName("PK__CAT_RESP__B0DAD510467BE849");

                entity.ToTable("CAT_RESPONSABLE_ACTIVIDAD");

                entity.Property(e => e.DescripcionResponsableActividad)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_RESPONSABLE_CONTRATO>(entity =>
            {
                entity.HasKey(e => e.IdResponsableContrato).HasName("PK__CAT_RESP__A1205958D8E5AF3C");

                entity.ToTable("CAT_RESPONSABLE_CONTRATO");

                entity.Property(e => e.DescripcionResponsableContrato)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_SUBACTIVIDADE>(entity =>
            {
                entity.HasKey(e => e.IdSubactividad).HasName("PK__CAT_SUBA__AF0D716C01157590");

                entity.ToTable("CAT_SUBACTIVIDADES");

                entity.Property(e => e.DescripcionSubactividad)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Unidad)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Actividad).WithMany(p => p.CAT_SUBACTIVIDADEs)
                    .HasForeignKey(d => d.ActividadId)
                    .HasConstraintName("FK_CAT_SUBACTIVIDADES_CAT_ACTIVIDADES_PRINCIPALES");

                entity.HasOne(d => d.TipoMantenimiento).WithMany(p => p.CAT_SUBACTIVIDADEs)
                    .HasForeignKey(d => d.TipoMantenimientoId)
                    .HasConstraintName("FK_CAT_SUBACTIVIDADES_CAT_TIPOS_MANTENIMIENTO");
            });

            modelBuilder.Entity<CAT_SUBCLASIFICACIONES_ACTIVIDADE>(entity =>
            {
                entity.HasKey(e => e.idSubClasificacionActividad).HasName("PK_SubclasificacionActividad");

                entity.ToTable("CAT_SUBCLASIFICACIONES_ACTIVIDADES");

                entity.Property(e => e.descripcionSubclasificacionActividad).IsUnicode(false);
            });

            modelBuilder.Entity<CAT_SUBDIRECCION>(entity =>
            {
                entity.HasKey(e => e.IdSubdireccion).HasName("PK__CAT_SUBD__6F5485CB3ABC970A");

                entity.ToTable("CAT_SUBDIRECCION");

                entity.Property(e => e.DescripcionSubdireccion)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_TIPOS_ANOMALIAS>(entity =>
            {
                entity.HasKey(e => e.idTipoAnomalia).HasName("PK_Anomalias");

                entity.ToTable("CAT_TIPOS_ANOMALIAS");

                entity.Property(e => e.descripcionTiposAnomalias).IsUnicode(false);

                entity.HasOne(d => d.idClasificacionActividadNavigation).WithMany(p => p.CAT_TIPOS_ANOMALIASes)
                    .HasForeignKey(d => d.idClasificacionActividad)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CAT_TIPOS_ANOMALIAS_CAT_CLASIFICACIONES");
            });

            modelBuilder.Entity<CAT_TIPOS_EQUIPO>(entity =>
            {
                entity.HasKey(e => e.IdTipoEquipo).HasName("PK__CAT_TIPO__B62FEC6743FE8F88");

                entity.ToTable("CAT_TIPOS_EQUIPOS");

                entity.Property(e => e.CodigoTipoEquipo)
                    .HasMaxLength(10)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionTipoEquipo)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_TIPOS_MANTENIMIENTO>(entity =>
            {
                entity.HasKey(e => e.IdTipoMantenimiento).HasName("PK__CAT_TIPO__6E56BE679C26A80C");

                entity.ToTable("CAT_TIPOS_MANTENIMIENTO");

                entity.Property(e => e.DescripcionTipoMantenimiento)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_TIPOS_OBJETO>(entity =>
            {
                entity.HasKey(e => e.IdTipoObjeto).HasName("PK__CAT_TIPO__CBADA71C1381B6A9");

                entity.ToTable("CAT_TIPOS_OBJETO");

                entity.Property(e => e.ClaveTipoObjeto)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionTipoObjeto)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_TIPO_OBRA>(entity =>
            {
                entity.HasKey(e => e.IdTipoObra).HasName("PK__CAT_TIPO__EC94F8527725772D");

                entity.ToTable("CAT_TIPO_OBRA");

                entity.Property(e => e.DescripcionTipoObra)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CAT_TipoActividad>(entity =>
            {
                entity.HasKey(e => e.ID_TipoActividad);

                entity.ToTable("CAT_TipoActividad");

                entity.Property(e => e.TipoActividadCodigo).HasMaxLength(4);
                entity.Property(e => e.TipoActividadNombre).HasMaxLength(50);
            });

            modelBuilder.Entity<CAT_TipoCalculo>(entity =>
            {
                entity.HasKey(e => e.TipoCalculoId);

                entity.ToTable("CAT_TipoCalculo");

                entity.Property(e => e.TipoCalculoCodigo).HasMaxLength(4);
                entity.Property(e => e.TipoCalculoNombre).HasMaxLength(50);
            });

            modelBuilder.Entity<CAT_TipoCargaArchivo>(entity =>
            {
                entity.HasKey(e => e.ID_TipoCargaArchivo);

                entity.ToTable("CAT_TipoCargaArchivo");

                entity.Property(e => e.TipoCargaCodigo).HasMaxLength(5);
                entity.Property(e => e.TipoCargaNombre).HasMaxLength(50);
            });

            modelBuilder.Entity<CAT_TipoPrograma>(entity =>
            {
                entity.HasKey(e => e.TipoProgramaId);

                entity.ToTable("CAT_TipoPrograma");

                entity.Property(e => e.Nombre).HasMaxLength(50);
            });

            modelBuilder.Entity<CatCategorium>(entity =>
            {
                entity.HasKey(e => e.CategoriaID).HasName("PK__CatCateg__F353C1C51A0C94F1");

                entity.HasIndex(e => e.Nombre, "UQ__CatCateg__75E3EFCF6E433610").IsUnique();

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Nombre).HasMaxLength(50);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CatClaseActividad>(entity =>
            {
                entity.HasKey(e => e.ClaseActividadID).HasName("PK__CatClase__86B2A971B30A941A");

                entity.ToTable("CatClaseActividad");

                entity.HasIndex(e => e.Nombre, "UQ__CatClase__75E3EFCFCFF565A8").IsUnique();

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<CatTipoActivoMantenimiento>(entity =>
            {
                entity.HasKey(e => e.TipoActivoID).HasName("PK__CatTipoA__F83C009E8DBB07D9");

                entity.ToTable("CatTipoActivoMantenimiento");

                entity.HasIndex(e => new { e.Nombre, e.CategoriaID }, "UQ_TipoActivoMantenimiento").IsUnique();

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Nombre).HasMaxLength(120);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.Categoria).WithMany(p => p.CatTipoActivoMantenimientos)
                    .HasForeignKey(d => d.CategoriaID)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TipoActivoMantenimiento_Categoria");
            });

            modelBuilder.Entity<CatUnidadMedidaActividad>(entity =>
            {
                entity.HasKey(e => e.UnidadMedidaActividadID).HasName("PK__CatUnida__42802A6C76997640");

                entity.ToTable("CatUnidadMedidaActividad");

                entity.HasIndex(e => e.Nombre, "UQ__CatUnida__75E3EFCFD3E9FB7E").IsUnique();

                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Nombre).HasMaxLength(50);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<EQUIPO>(entity =>
            {
                entity.HasKey(e => e.IdEquipo).HasName("PK__EQUIPOS__D8052408608394C7");

                entity.ToTable("EQUIPOS");

                entity.HasIndex(e => new { e.IdInstalacion, e.NumeroSAPEquipo }, "IX_EQUIPOS_IdInstalacion_NumeroSAP");

                entity.HasIndex(e => e.NumeroSAPEquipo, "IX_EQUIPOS_NumeroSAPEquipo");

                entity.Property(e => e.ActivoFijo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CampoClasif)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.CentroCosto)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CentroPlanificacion)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.ClaseEquipo)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.CondicionOperativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.DenominacionSistema)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DenominacionTipo)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionEquipo)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.Emplazamiento)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.EquipoSuperior)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Fabricante)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.IndicadorABC)
                    .HasMaxLength(10)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroIdentificacionTecnica)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSAPEquipo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSerie)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.PerfilCatalogo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.StatusSistema)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.TagEquipo)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.TipoEquipoNombre)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.UbicacionTecnicaSistema)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.AgrupadorDenominacionNavigation).WithMany(p => p.EQUIPOs)
                    .HasForeignKey(d => d.AgrupadorDenominacion)
                    .HasConstraintName("FK_EQUIPOS_CatTipoActivoMantenimiento");

                entity.HasOne(d => d.IdActivoProduccionNavigation).WithMany(p => p.EQUIPOs)
                    .HasForeignKey(d => d.IdActivoProduccion)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EQUIPOS_CAT_ACTIVO_PRODUCCION");

                entity.HasOne(d => d.IdInstalacionNavigation).WithMany(p => p.EQUIPOs)
                    .HasForeignKey(d => d.IdInstalacion)
                    .HasConstraintName("FK_EQUIPOS_INSTALACIONES");

                entity.HasOne(d => d.IdTipoEquipoNavigation).WithMany(p => p.EQUIPOs)
                    .HasForeignKey(d => d.IdTipoEquipo)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_EQUIPOS_CatCategoria");

                entity.HasOne(d => d.Niveles).WithMany(p => p.EQUIPOs)
                    .HasForeignKey(d => d.NivelesId)
                    .HasConstraintName("FK_EQUIPOS_NivelesEquipos");
            });

            modelBuilder.Entity<Menu>(entity =>
            {
                entity.HasKey(e => e.IdMenu).HasName("PK__Menu__4D7EA8E1B0586849");

                entity.ToTable("Menu");

                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Icono).HasMaxLength(100);
                entity.Property(e => e.NombreMenu).HasMaxLength(150);
                entity.Property(e => e.UrlMenu).HasMaxLength(250);
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);
                entity.Property(e => e.UsuarioModificacion).HasMaxLength(100);
            });

            modelBuilder.Entity<MenuRol>(entity =>
            {
                entity.HasKey(e => e.IdMenuRol).HasName("PK__MenuRol__F8D2D5B60C0C6226");

                entity.ToTable("MenuRol");

                entity.Property(e => e.FechaAsignacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);

                entity.HasOne(d => d.IdMenuNavigation).WithMany(p => p.MenuRols)
                    .HasForeignKey(d => d.IdMenu)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MenuRol_Menu");

                entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.MenuRols)
                    .HasForeignKey(d => d.IdRol)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MenuRol_Rol");
            });

            modelBuilder.Entity<MontoPresupuestalActivo>(entity =>
            {
                entity.HasKey(e => e.IdMontoPresupuestal);

                entity.Property(e => e.montopresupuestal).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.IdActivoProduccionNavigation).WithMany(p => p.MontoPresupuestalActivos)
                    .HasForeignKey(d => d.IdActivoProduccion)
                    .HasConstraintName("FK_MontoPresupuestalActivos_CAT_ACTIVO_PRODUCCION");
            });

            modelBuilder.Entity<NivelesEquipo>(entity =>
            {
                entity.HasKey(e => e.IdNiveles);

                entity.Property(e => e.Niveles)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Permiso>(entity =>
            {
                entity.HasKey(e => e.IdPermiso).HasName("PK__Permiso__0D626EC8954C58ED");

                entity.ToTable("Permiso");

                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.Descripcion).HasMaxLength(250);
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.NombrePermiso).HasMaxLength(100);
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);
                entity.Property(e => e.UsuarioModificacion).HasMaxLength(100);
            });

            modelBuilder.Entity<Persona>(entity =>
            {
                entity.HasKey(e => e.IdPersona).HasName("PK__Persona__2EC8D2ACADFAF8BD");

                entity.ToTable("Persona");

                entity.Property(e => e.ApellidoMaterno).HasMaxLength(100);
                entity.Property(e => e.ApellidoPaterno).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Estatus)
                    .HasMaxLength(20)
                    .HasDefaultValue("Activo");
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.Nombre).HasMaxLength(150);
                entity.Property(e => e.Telefono).HasMaxLength(20);
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);
                entity.Property(e => e.UsuarioModificacion).HasMaxLength(100);
            });

            modelBuilder.Entity<Rol>(entity =>
            {
                entity.HasKey(e => e.IdRol).HasName("PK__Rol__2A49584C65DE0C7D");

                entity.ToTable("Rol");

                entity.HasIndex(e => e.NombreRol, "UQ__Rol__4F0B537F98C93289").IsUnique();

                entity.Property(e => e.Descripcion).HasMaxLength(250);
                entity.Property(e => e.Estatus)
                    .HasMaxLength(20)
                    .HasDefaultValue("Activo");
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.NombreRol).HasMaxLength(100);
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);
                entity.Property(e => e.UsuarioModificacion).HasMaxLength(100);
            });

            modelBuilder.Entity<RolPermiso>(entity =>
            {
                entity.HasKey(e => e.IdRolPermiso).HasName("PK__RolPermi__0CC73B1BD596565F");

                entity.ToTable("RolPermiso");

                entity.Property(e => e.FechaAsignacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);

                entity.HasOne(d => d.IdPermisoNavigation).WithMany(p => p.RolPermisos)
                    .HasForeignKey(d => d.IdPermiso)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RolPermiso_Permiso");

                entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.RolPermisos)
                    .HasForeignKey(d => d.IdRol)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RolPermiso_Rol");
            });

            modelBuilder.Entity<RolUsuario>(entity =>
            {
                entity.HasKey(e => e.IdRolUsuario).HasName("PK__RolUsuar__3FC7F91F79C04622");

                entity.ToTable("RolUsuario");

                entity.Property(e => e.FechaAsignacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);

                entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.RolUsuarios)
                    .HasForeignKey(d => d.IdRol)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RolUsuario_Rol");

                entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.RolUsuarios)
                    .HasForeignKey(d => d.IdUsuario)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RolUsuario_Usuario");
            });

            modelBuilder.Entity<STG_EQUIPO>(entity =>
            {
                entity.HasKey(e => e.StgId).HasName("PK__STG_EQUI__5B9073A7329CF54A");

                entity.ToTable("STG_EQUIPOS");

                entity.Property(e => e.AGRUPADOR_DENOMINACIÓN)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("AGRUPADOR DENOMINACIÓN");
                entity.Property(e => e.ActivoFijo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Activo_fijo).HasColumnName("Activo fijo");
                entity.Property(e => e.AgrupadorDenominacion)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.CampoClasif)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.Campo_clasif_)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Campo clasif.");
                entity.Property(e => e.CentroCosto)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CentroPlanificacion)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Centro_coste).HasColumnName("Centro coste");
                entity.Property(e => e.Centro_planif_).HasColumnName("Centro planif.");
                entity.Property(e => e.ClaseEquipo)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.Clase_de_Equipo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Clase de Equipo");
                entity.Property(e => e.Column27)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CondicionOperativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Denomin_tipo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Denomin.tipo");
                entity.Property(e => e.DenominacionPerfilCatalogo)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DenominacionSistema)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DenominacionTipo)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.Denominación_Perfil_de_Catálogo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Denominación Perfil de Catálogo");
                entity.Property(e => e.Denominación_sistema)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Denominación sistema");
                entity.Property(e => e.DescripcionEquipo)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.Emplazamiento)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.EquipoSuperior)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Equipo_superior).HasColumnName("Equipo superior");
                entity.Property(e => e.Fabr__Nº_serie)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Fabr. Nº-serie");
                entity.Property(e => e.Fabricante)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.INSTALACIÓN)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IdActivoProduccionTxt)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IndicadorABC)
                    .HasMaxLength(10)
                    .IsUnicode(false);
                entity.Property(e => e.Indicador_ABC)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Indicador ABC");
                entity.Property(e => e.InstalacionNombre)
                    .HasMaxLength(200)
                    .IsUnicode(false);
                entity.Property(e => e.LoadBatchId).HasDefaultValueSql("(newid())");
                entity.Property(e => e.LoadDatetime)
                    .HasPrecision(0)
                    .HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.Niveles)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroIdentificacionTecnica)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSAPEquipo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSerie)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.NºIdentif_técn_)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("NºIdentif.técn.");
                entity.Property(e => e.PerfilCatalogo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Perfil_catálogo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Perfil catálogo");
                entity.Property(e => e.RowHash).HasMaxLength(32);
                entity.Property(e => e.SourceFile)
                    .HasMaxLength(400)
                    .IsUnicode(false);
                entity.Property(e => e.SourceSheet)
                    .HasMaxLength(128)
                    .IsUnicode(false);
                entity.Property(e => e.StatusSistema)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Status_sistema)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Status sistema");
                entity.Property(e => e.TipoEquipoNombre)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.Tipo_de_equipo)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Tipo de equipo");
                entity.Property(e => e.UTInstalacion)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.UT_instalacion)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("UT instalacion");
                entity.Property(e => e.Ubicac_técnica_sistema)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("Ubicac.técnica sistema");
                entity.Property(e => e.UbicacionTecnicaSistema)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97598B336B");

                entity.ToTable("Usuario");

                entity.Property(e => e.Activo).HasDefaultValue(true);
                entity.Property(e => e.AspNetUserId).HasMaxLength(450);
                entity.Property(e => e.Cve_Depto).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(150);
                entity.Property(e => e.Estatus)
                    .HasMaxLength(20)
                    .HasDefaultValue("Activo");
                entity.Property(e => e.FechaCreacion)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.FechaUltimoAcceso).HasColumnType("datetime");
                entity.Property(e => e.Nombre).HasMaxLength(100);
                entity.Property(e => e.PemexId).HasMaxLength(50);
                entity.Property(e => e.UsuarioCreacion).HasMaxLength(100);
                entity.Property(e => e.UsuarioModificacion).HasMaxLength(100);

                entity.HasOne(d => d.AspNetUser).WithMany(p => p.Usuarios)
                    .HasForeignKey(d => d.AspNetUserId)
                    .HasConstraintName("FK_Usuario_AspNetUsers");

                entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Usuarios)
                    .HasForeignKey(d => d.IdPersona)
                    .HasConstraintName("FK_Usuario_Persona");
            });

            modelBuilder.Entity<Usuario_Permiso_Sector>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("Usuario_Permiso_Sector");

                entity.Property(e => e._294).HasColumnName("294");
                entity.Property(e => e._295).HasColumnName("295");
                entity.Property(e => e._296).HasColumnName("296");
                entity.Property(e => e._297).HasColumnName("297");
            });

            modelBuilder.Entity<Usuarios_Nivel>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToTable("Usuarios_Nivel");

                entity.Property(e => e.NivelId).HasMaxLength(50);
                entity.Property(e => e.Nivel_Usuario).HasMaxLength(100);
            });

            modelBuilder.Entity<VW_CONTRATOS_COMPLETO>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToView("VW_CONTRATOS_COMPLETO");

                entity.Property(e => e.Comentarios)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.Compania)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionContrato)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.DisponibleMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.DisponiblePorcentaje).HasColumnType("decimal(5, 2)");
                entity.Property(e => e.DisponibleUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.Especialidad)
                    .HasMaxLength(200)
                    .IsUnicode(false);
                entity.Property(e => e.EstatusContrato)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
                entity.Property(e => e.Gerencia)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.MontoEjercidoMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoEjercidoUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoActualMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoActualUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoContratadoMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMaximoContratadoUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMinimoContratadoMN).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MontoMinimoContratadoUSD).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.NumeroContrato)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroIniciativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSAPConsulta)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.ResidenciaAdministrativa)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<V_FORMATO_PBI_COMPLETO>(entity =>
            {
                entity
                    .HasNoKey()
                    .ToView("V_FORMATO_PBI_COMPLETO");

                entity.Property(e => e.ActivoProduccion)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.ActivoProduccionDescripcion)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.ClavePrograma)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.ClaveTipoObjeto)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.CondicionOperativa)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.CostoTotalAnual).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostoTotalTarea).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.CostoUnitarioActividad).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.DescripcionActividadGAE)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionActividadPrincipal)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionContrato)
                    .HasMaxLength(500)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionEquipo)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionEspecialidad)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionFaseObra)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionFrecuencia)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionInstalacionK)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionInstalacionSAP)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionIntervencionPozo)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionPrograma)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionResponsableActividad)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionResponsableContrato)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionSubactividad)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionTipoMantenimiento)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionTipoObjeto)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.DescripcionTipoObra)
                    .HasMaxLength(150)
                    .IsUnicode(false);
                entity.Property(e => e.Estatus)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.FechaCreacion).HasColumnType("datetime");
                entity.Property(e => e.FechaModificacion).HasColumnType("datetime");
                entity.Property(e => e.IdAnomalia)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IdHIM)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.IdInstalacionUT)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroContrato)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroPlanSAP)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.NumeroSAPEquipo)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Subdireccion)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.TagEquipo)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioCreacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.UsuarioModificacion)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });


        }

      

    }

}