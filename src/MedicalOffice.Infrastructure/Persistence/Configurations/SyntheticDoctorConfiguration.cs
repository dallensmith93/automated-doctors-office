using MedicalOffice.Domain.Doctors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalOffice.Infrastructure.Persistence.Configurations;

public sealed class SyntheticDoctorConfiguration : IEntityTypeConfiguration<SyntheticDoctor>
{
    public void Configure(EntityTypeBuilder<SyntheticDoctor> builder)
    {
        builder.ToTable("Doctors");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.SyntheticProfileCode).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Active).IsRequired();
        builder.Property(x => x.Specialty).HasMaxLength(120).IsRequired();
        builder.Property(x => x.TelehealthSupported).IsRequired();
        builder.Property(x => x.ExperienceLevel).HasConversion<string>().HasMaxLength(24).IsRequired();
        builder.Property(x => x.YearsExperience).IsRequired();
        builder.Property(x => x.DailyCapacity).IsRequired();
        builder.Property(x => x.CreatedUtc).IsRequired();
        builder.Property(x => x.UpdatedUtc).IsRequired();
        builder.Property(x => x.IsSynthetic).IsRequired();

        builder.HasIndex(x => x.SyntheticProfileCode);
        builder.HasIndex(x => x.Specialty);

        ConfigureStringCollection(builder.OwnsMany(x => x.Subspecialties), "DoctorSubspecialties", "Subspecialty");
        ConfigureStringCollection(builder.OwnsMany(x => x.AcceptedInsurances), "DoctorAcceptedInsurances", "Insurance");
        ConfigureStringCollection(builder.OwnsMany(x => x.Languages), "DoctorLanguages", "Language");
        ConfigureStringCollection(builder.OwnsMany(x => x.VisitTypes), "DoctorVisitTypes", "VisitType");

        builder.OwnsMany(x => x.ScheduleTemplates, navigation =>
        {
            navigation.ToTable("DoctorScheduleTemplates");
            navigation.WithOwner().HasForeignKey("DoctorId");
            navigation.Property<int>("Id");
            navigation.HasKey("Id");
            navigation.Property(x => x.DayOfWeek).HasConversion<int>().IsRequired();
            navigation.Property(x => x.StartTime).IsRequired();
            navigation.Property(x => x.EndTime).IsRequired();
            navigation.Property(x => x.SlotLengthMinutes).IsRequired();
            navigation.Property(x => x.Note).HasMaxLength(240);
        });

        builder.OwnsMany(x => x.ReferralPatterns, navigation =>
        {
            navigation.ToTable("DoctorReferralPatterns");
            navigation.WithOwner().HasForeignKey("DoctorId");
            navigation.Property<int>("Id");
            navigation.HasKey("Id");
            navigation.Property(x => x.Specialty).HasMaxLength(120).IsRequired();
            navigation.Property(x => x.Rationale).HasMaxLength(240).IsRequired();
            navigation.Property(x => x.Priority).IsRequired();
        });
    }

    private static void ConfigureStringCollection(
        OwnedNavigationBuilder<SyntheticDoctor, DoctorStringValue> navigation,
        string tableName,
        string columnName)
    {
        navigation.ToTable(tableName);
        navigation.WithOwner().HasForeignKey("DoctorId");
        navigation.Property<int>("Id");
        navigation.HasKey("Id");
        navigation.Property(x => x.Value).HasColumnName(columnName).HasMaxLength(120).IsRequired();
    }
}
