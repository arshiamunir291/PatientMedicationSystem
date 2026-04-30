using PatientMedicationSystem.Data;
using PatientMedicationSystem.Data.Interfaces;
using PatientMedicationSystem.Repositories;
using PatientMedicationSystem.Repositories.Interfaces;
using PatientMedicationSystem.Services;
using PatientMedicationSystem.Services.Interfaces;

namespace PatientMedicationSystem.Infastructure
{
    public static class DependencyRegistrar
    {
        public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
        {
            #region DbContext
            services.AddScoped<IDbContext, DbContext>();
            #endregion

            #region Repositories
            services.AddScoped<IPatientRepository, PatientRepository>();
            services.AddScoped<IPhysicianRepository, PhysicianRepository>();
            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            #endregion

            #region Services
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IPhysicianService, PhysicianService>();
            services.AddScoped<IAppointmentService, AppointmentService>();
            #endregion

            return services;
        }
    }
}