using Clinic.DBModels;
using Microsoft.EntityFrameworkCore;

namespace Clinic;

public partial class ClinicContext : DbContext
{
    public ClinicContext()
    {
    }

    public ClinicContext(DbContextOptions<ClinicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentDiagnosis> AppointmentDiagnoses { get; set; }

    public virtual DbSet<AppointmentExamination> AppointmentExaminations { get; set; }

    public virtual DbSet<AppointmentService> AppointmentServices { get; set; }

    public virtual DbSet<Diagnosis> Diagnoses { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Examination> Examinations { get; set; }

    public virtual DbSet<FinancialAccounting> FinancialAccountings { get; set; }

    public virtual DbSet<MedicalCard> MedicalCards { get; set; }

    public virtual DbSet<Medication> Medications { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PrescribedMedication> PrescribedMedications { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Specialty> Specialties { get; set; }

    public virtual DbSet<SpecialtyService> SpecialtyServices { get; set; }

    public virtual DbSet<Time> Times { get; set; }

    public virtual DbSet<UserActionLog> UserActionLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DMYTRO;Database=Clinic;TrustServerCertificate=True;Trusted_Connection=True").EnableSensitiveDataLogging();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__8ECDFCC22DBF179A");

            entity.Property(e => e.ClinicalDiagnosis)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Comment)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TotalAmountPaid).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AppointmentEmployee).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.AppointmentEmployeeId)
                .HasConstraintName("FK__Appointme__Appoi__4F7CD00D");

            entity.HasOne(d => d.AppointmentMedicalCard).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.AppointmentMedicalCardId)
                .HasConstraintName("FK__Appointme__Appoi__4D94879B");

            entity.HasOne(d => d.AppointmentPatient).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.AppointmentPatientId)
                .HasConstraintName("FK__Appointme__Appoi__4E88ABD4");
        });

        modelBuilder.Entity<AppointmentDiagnosis>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Appointm__FBDF78E9A38E32AB");

            entity.HasOne(d => d.AppointmentDiagnosisNavigation).WithMany(p => p.AppointmentDiagnoses)
                .HasForeignKey(d => d.AppointmentDiagnosisId)
                .HasConstraintName("FK__Appointme__Appoi__52593CB8");

            entity.HasOne(d => d.DiagnosisAppointment).WithMany(p => p.AppointmentDiagnoses)
                .HasForeignKey(d => d.DiagnosisAppointmentId)
                .HasConstraintName("FK__Appointme__Diagn__534D60F1");
        });

        modelBuilder.Entity<AppointmentExamination>(entity =>
        {
			entity.HasKey(e => e.RecordId).HasName("PK__Appointm__D5AD1F24D1ABF879");

			entity.HasOne(ae => ae.AppointmentExaminationNavigation)
				.WithMany(a => a.AppointmentExaminations)
				.HasForeignKey(ae => ae.AppointmentExaminationId)
				.HasConstraintName("FK__Appointme__Appoi__5629CD9C");

			entity.HasOne(ae => ae.ExaminationAppointment)
				.WithMany(e => e.AppointmentExaminations)
				.HasForeignKey(ae => ae.ExaminationAppointmentId)
				.HasConstraintName("FK__Appointme__Exami__571DF1D5");
		});

        modelBuilder.Entity<AppointmentService>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Appointm__FBDF78E956850C0C");

            entity.HasOne(d => d.AppointmentServiceNavigation).WithMany(p => p.AppointmentServices)
                .HasForeignKey(d => d.AppointmentServiceId)
                .HasConstraintName("FK__Appointme__Appoi__59FA5E80");

            entity.HasOne(d => d.ServiceAppointment).WithMany(p => p.AppointmentServices)
                .HasForeignKey(d => d.ServiceAppointmentId)
                .HasConstraintName("FK__Appointme__Servi__5AEE82B9");
        });

        modelBuilder.Entity<Diagnosis>(entity =>
        {
            entity.HasKey(e => e.DiagnosisId).HasName("PK__Diagnose__0C54CC73B9769212");

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.DiagnosisName)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK__Document__1ABEEF0FC768DF40");

            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.DocumentName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.DocumentMedicalCard).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentMedicalCardId)
                .HasConstraintName("FK__Documents__Docum__5DCAEF64");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F11B468906D");

            entity.Property(e => e.Department)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MiddleName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Salary).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.EmployeeSpecialty).WithMany(p => p.Employees)
                .HasForeignKey(d => d.EmployeeSpecialtyId)
                .HasConstraintName("FK__Employees__Emplo__4AB81AF0");
        });

        modelBuilder.Entity<Examination>(entity =>
        {
			entity.HasKey(e => e.ExaminationId).HasName("PK__Examinat__C4A924208709BFD9");

            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FinancialAccounting>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Financia__55433A6BEA385907");

            entity.ToTable("FinancialAccounting");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TransactionDescription).HasColumnType("text");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Manager).WithMany(p => p.FinancialAccountings)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK__Financial__Manag__6383C8BA");
        });

        modelBuilder.Entity<MedicalCard>(entity =>
        {
            entity.HasKey(e => e.MedicalCardId).HasName("PK__MedicalC__931EC25670A45F2A");

            entity.Property(e => e.Allergies)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ChronicIllnesses)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Notes)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.MedicalCardPatient).WithMany(p => p.MedicalCards)
                .HasForeignKey(d => d.MedicalCardPatientId)
                .HasConstraintName("FK__MedicalCa__Medic__47DBAE45");
        });

        modelBuilder.Entity<Medication>(entity =>
        {
            entity.HasKey(e => e.MedicationId).HasName("PK__Medicati__62EC1AFA37B5566D");

            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.PatientId).HasName("PK__Patients__970EC366EE7EB6B4");

            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MiddleName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PrescribedMedication>(entity =>
        {
            entity.HasKey(e => e.PrescriptionId).HasName("PK__Prescrib__401308328B500E40");

            entity.Property(e => e.Comment)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Duration)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.MedicationName)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.PrescribedAppointment).WithMany(p => p.PrescribedMedications)
                .HasForeignKey(d => d.PrescribedAppointmentId)
                .HasConstraintName("FK__Prescribe__Presc__60A75C0F");
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B49257BBB10");

            entity.ToTable("Schedule");

            entity.HasOne(d => d.ScheduleEmployee).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.ScheduleEmployeeId)
                .HasConstraintName("FK__Schedule__Schedu__66603565");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__Services__C51BB00ABFCB08A4");

            entity.Property(e => e.Category)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Cost).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Specialty>(entity =>
        {
            entity.HasKey(e => e.SpecialtyId).HasName("PK__Specialt__D768F6A8096CA650");

            entity.ToTable("Specialty");

            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SpecialtyService>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("PK__Specialt__FBDF78E92E1638E2");

            entity.HasOne(d => d.ServiceSpecialty).WithMany(p => p.SpecialtyServices)
                .HasForeignKey(d => d.ServiceSpecialtyId)
                .HasConstraintName("FK__Specialty__Servi__403A8C7D");

            entity.HasOne(d => d.SpecialtyServiceNavigation).WithMany(p => p.SpecialtyServices)
                .HasForeignKey(d => d.SpecialtyServiceId)
                .HasConstraintName("FK__Specialty__Speci__3F466844");
        });

        modelBuilder.Entity<Time>(entity =>
        {
            entity.HasKey(e => e.TimeId).HasName("PK__Times__E04ED947D50DF2A7");

            entity.Property(e => e.Status)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.TimeSchedule).WithMany(p => p.Times)
                .HasForeignKey(d => d.TimeScheduleId)
                .HasConstraintName("FK__Times__TimeSched__693CA210");
        });

        modelBuilder.Entity<UserActionLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__UserActi__5E548648A75AD32B");

            entity.ToTable("UserActionLog");

            entity.Property(e => e.ActionDateTime).HasColumnType("datetime");
            entity.Property(e => e.ActionType).HasMaxLength(255);

            entity.HasOne(d => d.User).WithMany(p => p.UserActionLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__UserActio__UserI__6C190EBB");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
